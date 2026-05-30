using Newtonsoft.Json;

namespace Core.Shared.Payment
{
    public abstract class BasePaymentDataResponse
    {
        [JsonProperty("invoiceKey")]
        public string InvoiceKey { get; set; }

        [JsonProperty("invoiceId")]
        public string InvoiceId { get; set; }
    }
}