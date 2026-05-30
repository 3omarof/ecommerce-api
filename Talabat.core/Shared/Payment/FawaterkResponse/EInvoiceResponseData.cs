using Newtonsoft.Json;

namespace Core.Shared.Payment
{
    public class EInvoiceResponseData : BasePaymentDataResponse
    {
        [JsonProperty("url")]
        public string Url { get; set; }
    }
}