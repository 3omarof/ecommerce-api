using Talabat.core.Shared.Results;
using Core.Shared.Payment;

namespace Talabat.core.Services.contract
{
    public interface IPaymentWebhookService
    {
        Task<Result> HandleSuccessWebhookAsync(WebHookModel webhook, CancellationToken cancellationToken = default);

        Task<Result> HandleSuccessWebhookAsync(string invoiceReference, CancellationToken cancellationToken = default);

        Task<Result> HandleFailedWebhookAsync(FaliledWebHook webhook, CancellationToken cancellationToken = default);

        Task<Result> HandleCancelledWebhookAsync(CancelTransactionModel cancelTransaction, CancellationToken cancellationToken = default);
    }
}
