using Newtonsoft.Json;

namespace Core.Shared.Payment.FawaterkRequest
{
    public class EInvoiceRedirectionUrls
    {

        [JsonProperty("successUrl")]
        public string? OnSuccess { get; set; }

        [JsonProperty("failUrl")]
        public string? OnFailure { get; set; }

        [JsonProperty("pendingUrl")]
        public string? OnPending { get; set; }
    }
}