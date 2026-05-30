using Core.Shared.Payment;
using Core.Shared.Payment.FawaterkRequest;
using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IPaymentHandlerService
    {
        Task<Result<EInvoiceResponseData>> InitiatePaymentAsync(Guid orderId, Guid userId, int paymentMethodId, EInvoiceRedirectionUrls? redirectionUrls = null);
    }
}
