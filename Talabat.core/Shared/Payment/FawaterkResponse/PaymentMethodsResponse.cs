using System.Text.Json.Serialization;

namespace Core.Shared.Payment
{
    public class PaymentMethodsResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("data")]
        public List<PaymentMethoodModel> Data { get; set; }
    }
}