using Microsoft.Extensions.Logging;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Specifications.OrderSpecs;

namespace TalabatAPI.Jobs
{
    public class PaymentReconciliationJob
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IPaymentService _paymentService;
        private readonly IOrderService _orderService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentReconciliationJob> _logger;

        public PaymentReconciliationJob(
            IGenericRepository<Order> orderRepository,
            IPaymentService paymentService,
            IOrderService orderService,
            IUnitOfWork unitOfWork,
            ILogger<PaymentReconciliationJob> logger)
        {
            _orderRepository = orderRepository;
            _paymentService = paymentService;
            _orderService = orderService;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ReconcilePendingPaymentsAsync()
        {
            try
            {
                _logger.LogInformation("Starting payment reconciliation job");

                var processingSpec = new ProcessingPaymentOrdersSpecification();
                var processingOrders = await _orderRepository.GetAllWithSpecAsync(processingSpec);

                foreach (var order in processingOrders)
                {
                    try
                    {
                        var paymentStatus = await _paymentService.CheckInvoiceStatusAsync(order.PaymentReference!);

                        if (paymentStatus == PaymentStatus.Succeeded)
                        {
                            order.PaymentStatus = PaymentStatus.Succeeded;
                            order.PaymentCompletedAt = DateTimeOffset.UtcNow;
                            order.Status = OrderStatus.Confirmed;

                            _orderRepository.Update(order);
                            await _unitOfWork.SaveChangesAsync();

                            _logger.LogInformation("Reconciled successful payment for order {OrderId}", order.Id);
                        }
                        else if (paymentStatus == PaymentStatus.Failed)
                        {
                            order.PaymentStatus = PaymentStatus.Failed;
                            order.Status = OrderStatus.PaymentFailed;

                            _orderRepository.Update(order);
                            await _unitOfWork.SaveChangesAsync();

                            _logger.LogInformation("Reconciled failed payment for order {OrderId}", order.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error reconciling payment for order {OrderId}", order.Id);
                    }
                }

                var cutoffTime = DateTimeOffset.UtcNow.AddHours(-5);
                var pendingSpec = new PendingPaymentOrdersSpecification(cutoffTime);
                var pendingOrders = await _orderRepository.GetAllWithSpecAsync(pendingSpec);

                foreach (var order in pendingOrders)
                {
                    try
                    {
                        var cancelResult = await _orderService.CancelOrderAsync(order.Id, order.UserId);
                        if (cancelResult.IsSuccess)
                        {
                            _logger.LogInformation("Auto-cancelled pending order {OrderId} after 5 hours", order.Id);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to auto-cancel pending order {OrderId}: {Error}", order.Id, cancelResult.Error.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error auto-cancelling pending order {OrderId}", order.Id);
                    }
                }

                _logger.LogInformation("Completed payment reconciliation job. Processed {ProcessingCount} processing orders and {PendingCount} pending orders.", processingOrders.Count, pendingOrders.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in payment reconciliation job");
            }
        }
    }
}