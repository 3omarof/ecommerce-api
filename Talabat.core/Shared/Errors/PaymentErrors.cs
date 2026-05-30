using Talabat.core.Shared.Results;

namespace Talabat.core.Shared.Errors
{
    public static class PaymentErrors
    {
        public static readonly Error PaymentMethodNotFound = new("Payment.MethodNotFound", "Payment method not found.");
        public static readonly Error InvalidPaymentMethod = new("Payment.InvalidMethod", "Invalid payment method.");
        public static readonly Error PaymentLinkCreationFailed = new("Payment.LinkCreationFailed", "Failed to create payment link.");
        public static readonly Error PaymentStatusCheckFailed = new("Payment.StatusCheckFailed", "Failed to check payment status.");
        public static readonly Error InvalidWebhookSignature = new("Payment.InvalidSignature", "Webhook signature verification failed.");
        public static readonly Error DuplicateWebhook = new("Payment.DuplicateWebhook", "Duplicate webhook received.");
        public static readonly Error WebhookProcessingFailed = new("Payment.WebhookProcessingFailed", "Failed to process webhook.");
        public static readonly Error PaymentAlreadyProcessed = new("Payment.AlreadyProcessed", "Payment has already been processed.");
        public static readonly Error CannotCancelPaidOrder = new("Payment.CannotCancelPaidOrder", "Cannot manually cancel orders with successful online payments.");
        public static readonly Error FawryOtpGenerationFailed = new("Payment.FawryOtpFailed", "Failed to generate Fawry OTP.");
        public static readonly Error InsufficientPaymentAmount = new("Payment.InsufficientAmount", "Payment amount does not match order total.");
        public static readonly Error OrderNotPendingPayment = new("Payment.OrderNotPendingPayment", "Order is not in pending payment status.");
    }
}
