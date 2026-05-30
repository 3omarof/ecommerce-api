using Talabat.core.Domain;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.OrderSpecs;

namespace Talabat.Services.Orders
{
    public class OrderStateService : IOrderStateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<Talabat.core.Entites.Product> _productRepo;

        public OrderStateService(
            IUnitOfWork unitOfWork,
            IGenericRepository<Order> orderRepo,
            IGenericRepository<Talabat.core.Entites.Product> productRepo)
        {
            _unitOfWork = unitOfWork;
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public Task<Result<Order>> ConfirmAsync(Guid orderId, string performedBy)
            => TransitionAsync(orderId, OrderStatus.Confirmed, performedBy);

        public Task<Result<Order>> MarkPackedAsync(Guid orderId, string performedBy)
            => TransitionAsync(orderId, OrderStatus.Packed, performedBy, deductStock: true);

        public Task<Result<Order>> MarkShippedAsync(Guid orderId, string performedBy)
            => TransitionAsync(orderId, OrderStatus.Shipped, performedBy);

        public Task<Result<Order>> MarkDeliveredAsync(Guid orderId, string performedBy)
            => TransitionAsync(orderId, OrderStatus.Delivered, performedBy);

        public Task<Result<Order>> RefundAsync(Guid orderId, string performedBy, string? note = null)
            => TransitionAsync(orderId, OrderStatus.Refunded, performedBy, note: note, releaseStock: true);

        public Task<Result<Order>> FailAsync(Guid orderId, string performedBy)
            => TransitionAsync(orderId, OrderStatus.PaymentFailed, performedBy, releaseStock: true);

        private async Task<Result<Order>> TransitionAsync(
            Guid orderId,
            OrderStatus targetStatus,
            string performedBy,
            string? note = null,
            bool deductStock = false,
            bool releaseStock = false)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(orderId);
            var order = await _orderRepo.GetByIdWithSpecAsync(spec);

            if (order == null)
                return Result<Order>.Failure(core.Shared.Errors.OrderErrors.OrderNotFound);

            var transitionResult = OrderStateMachine.Transition(order, targetStatus, performedBy, note);
            if (transitionResult.IsFailure)
                return Result<Order>.Failure(transitionResult.Error);

            if (deductStock)
                await DeductStockAsync(order);
            else if (releaseStock)
                await ReleaseStockAsync(order);

            _orderRepo.Update(order);

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                return Result<Order>.Failure(new core.Shared.Results.Error("Order.TransitionFailed", "Failed to save state transition."));

            return Result<Order>.Success(order);
        }

        private async Task DeductStockAsync(Order order)
        {
            foreach (var item in order.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ItemOrdered.ProductId);
                if (product == null) continue;
                product.ConfirmReservation(item.Quantity);
                _productRepo.Update(product);
            }
        }

        private async Task ReleaseStockAsync(Order order)
        {
            foreach (var item in order.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ItemOrdered.ProductId);
                if (product == null) continue;
                product.ReleaseReservation(item.Quantity);
                _productRepo.Update(product);
            }
        }
    }
}

