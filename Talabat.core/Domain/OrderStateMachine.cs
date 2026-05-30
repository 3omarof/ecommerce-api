using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Shared.Errors;
using Talabat.core.Shared.Results;

namespace Talabat.core.Domain
{
    public static class OrderStateMachine
    {
        private static readonly Dictionary<OrderStatus, HashSet<OrderStatus>> AllowedTransitions = new()
        {
            [OrderStatus.Pending] = [OrderStatus.Confirmed, OrderStatus.Cancelled],
            [OrderStatus.Confirmed] = [OrderStatus.PaymentReceived, OrderStatus.PaymentFailed, OrderStatus.Cancelled],
            [OrderStatus.PaymentReceived] = [OrderStatus.Packed, OrderStatus.Refunded],
            [OrderStatus.PaymentFailed] = [OrderStatus.Cancelled],
            [OrderStatus.Packed] = [OrderStatus.Shipped],
            [OrderStatus.Shipped] = [OrderStatus.Delivered],
            [OrderStatus.Delivered] = [],
            [OrderStatus.Refunded] = [],
            [OrderStatus.Cancelled] = [],
        };

        public static bool CanTransition(OrderStatus from, OrderStatus to)
            => AllowedTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);

        public static Result Transition(Order order, OrderStatus to, string performedBy, string? note = null)
        {
            if (!CanTransition(order.Status, to))
                return Result.Failure(Shared.Errors.OrderErrors.InvalidTransition(order.Status, to));

            order.AddTransition(order.Status, to, performedBy, note);
            order.Status = to;

            return Result.Success();
        }
    }
}