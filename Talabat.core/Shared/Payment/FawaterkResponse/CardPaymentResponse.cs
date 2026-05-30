namespace Core.Shared.Payment
{
    public class CardPaymentResponse : BasePaymentResponse
    {
        public string RedirectTo { get; set; }
    }
}