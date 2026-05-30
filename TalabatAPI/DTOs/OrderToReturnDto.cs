using System;
using System.Collections.Generic;

namespace TalabatAPI.DTOs
{
    public class OrderToReturnDto
    {
        public Guid ID { get; set; }
        public string BuyerEmail { get; set; } = string.Empty;
        public DateTimeOffset OrderDate { get; set; }
        public AddressDto ShippingAddress { get; set; } = null!;
        public string DeliveryMethod { get; set; } = string.Empty;
        public decimal ShippingPrice { get; set; }
        public IReadOnlyList<OrderItemDto> Items { get; set; } = null!;
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentIntentId { get; set; } = string.Empty;
        public string PaymentType { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string? PaymentReference { get; set; }
    }
}
