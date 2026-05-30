using System.Runtime.Serialization;

namespace Talabat.core.Entites.Order_Aggregate
{
    public enum PaymentStatus
    {
        [EnumMember(Value = "Pending")]
        Pending,

        [EnumMember(Value = "Processing")]
        Processing,

        [EnumMember(Value = "Succeeded")]
        Succeeded,

        [EnumMember(Value = "Failed")]
        Failed,

        [EnumMember(Value = "Cancelled")]
        Cancelled
    }
}
