using Core.Shared.Payment;
using core.Shared.Payment;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Shared.Requests;
using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IOrderService
    {
        Task<Result<Order>> CreateOrderAsync(CreateOrderRequest request);

        Task<Result<OrderPaymentStatusDto>> GetOrderSummaryAsync(Guid OrderId, Guid userId, CancellationToken cancellationToken);

        Task<Result<IReadOnlyList<Order>>> GetOrdersForUserAsync(Guid UserId);

        Task<Result<Order?>> GetOrderByIdForUserAsync(Guid orderId, Guid UserID);

        Task<Result<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethodsAsync();

        Task<Result<Order>> CancelOrderAsync(Guid orderId, Guid UserId);
    }
}