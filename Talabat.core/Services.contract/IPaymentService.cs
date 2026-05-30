using Core.Shared.Payment;
using Core.Shared.Payment.FawaterkRequest;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IPaymentService
    {
       
        Task<EInvoiceResponseData?> CreateEInvoiceAsync(EInvoiceRequestModel eInvoice);

        Task<IList<PaymentMethoodModel>?> GetPaymentMethods();

        Task<BasePaymentResponse?> GeneralPay(EInvoiceRequestModel invoice);

        bool VerifyWebhook(WebHookModel webHook);

        bool VerifyCancelTransaction(CancelTransactionModel cancelTransaction);

        bool VerifyApiKeyTransaction(string apiKey);

        Task<PaymentStatus> CheckInvoiceStatusAsync(string invoiceReference);
    }
}