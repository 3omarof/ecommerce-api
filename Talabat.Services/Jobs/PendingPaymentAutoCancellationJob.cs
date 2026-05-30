using Microsoft.Extensions.Logging;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Specifications.OrderSpecs;

namespace TalabatAPI.Jobs
{
    public class PendingPaymentAutoCancellationJob
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PendingPaymentAutoCancellationJob> _logger;
        private static readonly TimeSpan PaymentTimeout = TimeSpan.FromHours(5);

        public PendingPaymentAutoCancellationJob(
            IGenericRepository<Order> orderRepository,
            IUnitOfWork unitOfWork,
            ILogger<PendingPaymentAutoCancellationJob> logger)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task AutoCancelPendingPaymentsAsync()
        {
            try
            {
                _logger.LogInformation("Starting auto-cancellation job for pending payments");

                var cutoffTime = DateTimeOffset.UtcNow.Subtract(PaymentTimeout);
                var spec = new PendingPaymentOrdersSpecification(cutoffTime);
                var pendingOrders = await _orderRepository.GetAllWithSpecAsync(spec);

                foreach (var order in pendingOrders)
                {
                    try
                    {
                        order.PaymentStatus = PaymentStatus.Cancelled;
                        order.Status = OrderStatus.Cancelled;

                        _orderRepository.Update(order);
                        await _unitOfWork.SaveChangesAsync();

                        _logger.LogInformation("Auto-cancelled pending payment for order {OrderId}", order.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error auto-cancelling pending payment for order {OrderId}", order.Id);
                    }
                }

                _logger.LogInformation("Completed auto-cancellation job. Processed {Count} orders", pendingOrders.Count());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in auto-cancellation job");
            }
        }
    }
}