using System.Runtime.Serialization;

namespace Talabat.core.Entites.Order_Aggregate
{
    public enum PaymentType
    {
        [EnumMember(Value = "Cash")]
        Cash,

        [EnumMember(Value = "Online")]
        Online
    }
}
