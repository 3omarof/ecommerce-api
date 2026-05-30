using Talabat.core.Shared.Results;

namespace Talabat.core.Shared.Errors
{
    public static class OrderErrors
    {
        public static readonly Error OrderNotFound             = new("Order.NotFound", "Order not found.");
        public static readonly Error InvalidDeliveryMethod     = new("Order.InvalidDelivery", "Invalid delivery method.");
        public static readonly Error CannotCancel              = new("Order.CannotCancel", "Cannot cancel at this stage.");
        public static readonly Error CannotCancelShipped       = new("Order.CannotCancelShipped", "Shipped or delivered orders cannot be cancelled.");
        public static readonly Error CancellationWindowExpired = new("Order.CancellationWindowExpired", "The 30-minute cancellation window has expired.");
        public static readonly Error CreateFailed              = new("Order.CreateFailed", "Failed to create order.");
        public static readonly Error CancelFailed              = new("Order.CancelFailed", "Failed to cancel order.");
        
        public static Error InvalidTransition(Talabat.core.Entites.Order_Aggregate.OrderStatus from, Talabat.core.Entites.Order_Aggregate.OrderStatus to)
            => new("Order.InvalidTransition", $"Cannot transition order from {from} to {to}.");
    }
}
