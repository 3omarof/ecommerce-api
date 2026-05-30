using System.Threading.Tasks;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IOrderStateService
    {
        Task<Result<Order>> ConfirmAsync(Guid orderId, string performedBy);
        Task<Result<Order>> MarkPackedAsync(Guid orderId, string performedBy);
        Task<Result<Order>> MarkShippedAsync(Guid orderId, string performedBy);
        Task<Result<Order>> MarkDeliveredAsync(Guid orderId, string performedBy);
        Task<Result<Order>> RefundAsync(Guid orderId, string performedBy, string? note = null);
        Task<Result<Order>> FailAsync(Guid orderId, string performedBy);
    }
}

