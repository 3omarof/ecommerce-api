using core.Shared.Payment;
using Core.Shared.Payment;
using Microsoft.Extensions.Logging;
using Talabat.core.Entites;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Errors;
using Talabat.core.Shared.Requests;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.OrderSpecs;
using Talabat.Services.Resilience;
using BasketErrors = Talabat.core.Shared.Results.BasketErrors;

namespace Talabat.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<DeliveryMethod> _deliveryMethodRepo;
        private readonly ConcurrencyRetryPolicy _retryPolicy;
        private readonly ILogger<OrderService> _logger;

        private static readonly TimeSpan CancellationWindow = TimeSpan.FromMinutes(30);

        public OrderService(
            IBasketRepository basketRepo,
            IUnitOfWork unitOfWork,
            IGenericRepository<Order> orderRepo,
            IGenericRepository<Product> productRepo,
            IGenericRepository<DeliveryMethod> deliveryMethodRepo,

            ILogger<OrderService> logger)
        {
            _basketRepo = basketRepo;
            _unitOfWork = unitOfWork;
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _deliveryMethodRepo = deliveryMethodRepo;

            _logger = logger;
        }

        public async Task<Result<Order>> CreateOrderAsync(CreateOrderRequest request)
        {
            var basket = await _basketRepo.GetBasketAsync(request.BasketId);
            if (basket == null)
                return Result<Order>.Failure(BasketErrors.BasketNotFound);

            if (!basket.Items.Any())
                return Result<Order>.Failure(BasketErrors.BasketEmpty);

            var productIds = basket.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _productRepo.GetByIdsAsync(productIds);

            if (products.Count != productIds.Count)
                return Result<Order>.Failure(OrderErrors.OrderNotFound);

            foreach (var item in basket.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product == null)
                    return Result<Order>.Failure(new Error("Invalid ProductId", $"Product Id : {item.ProductId} in basket is invalid"));
                if (product.AvailableQuantity < item.Quantity)
                    return Result<Order>.Failure(new Error("Order.InsufficientStock", $"Not enough stock for '{product.Name}'."));
            }

            var orderItems = new List<OrderItem>();
            foreach (var item in basket.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);

                product.Reserve(item.Quantity);
                _productRepo.Update(product);

                var itemSnapshot = new ProductItemOrdered(product.Id, product.Name, product.PictureUrl);
                orderItems.Add(new OrderItem(itemSnapshot, product.Price, item.Quantity));
            }

            var deliveryMethod = await _deliveryMethodRepo.GetByIdAsync(request.DeliveryMethodId);
            if (deliveryMethod == null)
                return Result<Order>.Failure(OrderErrors.InvalidDeliveryMethod);

            var subtotal = orderItems.Sum(i => i.Price * i.Quantity);
            var order = new Order(request.UserId, request.ShippingAddress, deliveryMethod, orderItems, subtotal, request.PaymentType, request.UserEmail);

            if (request.PaymentType == PaymentType.Online && request.PaymentMethodType.HasValue)
            {
                ProcessOnlinePaymentMethod(order, request.PaymentMethodType.Value);
            }

            _orderRepo.Add(order);

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                return Result<Order>.Failure(OrderErrors.CreateFailed);

            var spec = new OrderWithItemsAndDeliveryMethodSpecification(order.Id, request.UserId);
            var persistedOrder = await _orderRepo.GetByIdWithSpecAsync(spec);
            if (persistedOrder == null)
                return Result<Order>.Failure(OrderErrors.CreateFailed);

            await _basketRepo.DeleteBasketAsync(request.BasketId);
            return Result<Order>.Success(persistedOrder);
        }

        public async Task<Result<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethodsAsync()
        {
            var methods = await _deliveryMethodRepo.GetAllAsync();
            return Result<IReadOnlyList<DeliveryMethod>>.Success(methods);
        }

        public async Task<Result<Order?>> GetOrderByIdForUserAsync(Guid orderId, Guid userId)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(orderId, userId);
            var order = await _orderRepo.GetByIdWithSpecAsync(spec);
            if (order == null)
                return Result<Order?>.Failure(OrderErrors.OrderNotFound);
            return Result<Order?>.Success(order);
        }

        public async Task<Result<IReadOnlyList<Order>>> GetOrdersForUserAsync(Guid userId)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(userId);
            var orders = await _orderRepo.GetAllWithSpecAsync(spec);

            return Result<IReadOnlyList<Order>>.Success(orders);
        }

        public async Task<Result<Order>> CancelOrderAsync(Guid orderId, Guid userId)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(orderId, userId);
            var order = await _orderRepo.GetByIdWithSpecAsync(spec);

            if (order == null)
                return Result<Order>.Failure(OrderErrors.OrderNotFound);

            if (order.PaymentType == PaymentType.Online && order.PaymentStatus == PaymentStatus.Succeeded)
            {
                _logger.LogWarning("Cannot cancel order {OrderId} with successful online payment", orderId);
                return Result<Order>.Failure(PaymentErrors.CannotCancelPaidOrder);
            }

            if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Delivered)
                return Result<Order>.Failure(OrderErrors.CannotCancelShipped);

            var elapsed = DateTimeOffset.UtcNow - order.OrderDate;
            if (elapsed > CancellationWindow)
            {
                _logger.LogWarning("Order {OrderId} cancellation rejected — window expired.", orderId);
                return Result<Order>.Failure(OrderErrors.CancellationWindowExpired);
            }

            await RestockProductsAsync(order);

            order.Status = OrderStatus.Cancelled;
            if (order.PaymentType == PaymentType.Online && order.PaymentStatus == PaymentStatus.Pending)
                order.PaymentStatus = PaymentStatus.Cancelled;

            _orderRepo.Update(order);

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                return Result<Order>.Failure(OrderErrors.CancelFailed);

            return Result<Order>.Success(order);
        }

        private async Task RestockProductsAsync(Order order)
        {
            var stockWasDeducted = order.Status == OrderStatus.Packed;

            foreach (var item in order.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ItemOrdered.ProductId);
                if (product == null) continue;

                if (stockWasDeducted)
                    product.OnHandQuantity += item.Quantity;
                else
                    product.ReleaseReservation(item.Quantity);

                _productRepo.Update(product);
            }
        }

        public async Task<Result<OrderPaymentStatusDto>> GetOrderSummaryAsync(Guid OrderId, Guid userId, CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetByIdAsync(OrderId);
            if (order == null)
            {
                return Result<OrderPaymentStatusDto>.Failure(OrderErrors.OrderNotFound);
            }
            if (order.UserId != userId)
            {
                return Result<OrderPaymentStatusDto>.Failure(new Error("Order.Unauthorized", "You are not authorized to view this order."));
            }

            return Result<OrderPaymentStatusDto>.Success(new OrderPaymentStatusDto
            {
                OrderId = order.Id,

                OrderStatus = order.Status,
                PaymentStatus = order.PaymentStatus.ToString()
            });
        }

        private void ProcessOnlinePaymentMethod(Order order, PaymentMethod paymentMethodType)
        {
            switch (paymentMethodType)
            {
                case PaymentMethod.Card:
                    order.AddTransition(order.Status, order.Status, "PaymentMethodSelection", "Card payment method selected");
                    break;

                case PaymentMethod.Fawry:
                    order.AddTransition(order.Status, order.Status, "PaymentMethodSelection", "Fawry payment method selected");
                    break;

                case PaymentMethod.Ewallet:
                    order.AddTransition(order.Status, order.Status, "PaymentMethodSelection", "E-wallet payment method selected");
                    break;
            }
        }
    }
}