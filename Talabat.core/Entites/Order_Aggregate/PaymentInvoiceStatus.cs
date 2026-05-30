using System.Runtime.Serialization;

namespace Talabat.core.Entites.Order_Aggregate
{
    public enum PaymentInvoiceStatus
    {
        [EnumMember(Value = "Pending")]
        Pending,

        [EnumMember(Value = "Paid")]
        Paid,

        [EnumMember(Value = "Expired")]
        Expired,

        [EnumMember(Value = "Failed")]
        Failed,

        [EnumMember(Value = "Cancelled")]
        Cancelled
    }
}
