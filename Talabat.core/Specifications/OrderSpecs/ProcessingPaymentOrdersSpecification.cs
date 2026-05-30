using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.core.Specifications.OrderSpecs
{
    public class ProcessingPaymentOrdersSpecification : BaseSpecification<Order>
    {
        public ProcessingPaymentOrdersSpecification()
            : base(o => o.PaymentType == PaymentType.Online &&
                        o.PaymentStatus == PaymentStatus.Processing &&
                        !string.IsNullOrEmpty(o.PaymentReference))
        {
        }
    }

    public class PendingPaymentOrdersSpecification : BaseSpecification<Order>
    {
        public PendingPaymentOrdersSpecification(DateTimeOffset cutoffTime)
            : base(o => o.PaymentType == PaymentType.Online &&
                        o.PaymentStatus == PaymentStatus.Pending &&
                        o.OrderDate <= cutoffTime)
        {
        }
    }
}