using core.Shared.Payment;
using FluentValidation;

namespace TalabatAPI.DTOs
{
    public class OrderDto
    {
        public Guid BasketId { get; set; } = Guid.Empty;
        public Guid DeliveryMethodId { get; set; }
        public AddressDto ShippingAddress { get; set; } = null!;
        public Guid? userId { get; set; }
        public bool IsOnlinePayment { get; set; } = false;
        public PaymentMethod PaymentMethodType { get; set; }
    }

    public class OrderDtoValidator : AbstractValidator<OrderDto>
    {
        public OrderDtoValidator()
        {
            RuleFor(x => x.BasketId)
                .NotEmpty().WithMessage("Basket ID is required.");

            RuleFor(x => x.DeliveryMethodId)
                .NotEmpty().WithMessage("A valid delivery method must be selected.");

            RuleFor(x => x.ShippingAddress)
                .NotNull().WithMessage("Shipping address is required.")
                .SetValidator(new AddressDtoValidator());

            RuleFor(x => x.IsOnlinePayment)
                .Must((dto, isOnlinePayment) =>
                {
                    if (isOnlinePayment && dto.PaymentMethodType == PaymentMethod.None || dto.PaymentMethodType == PaymentMethod.Cash)
                        return false;
                    return true;
                }).WithMessage("A valid online payment method must be selected when IsOnlinePayment is true.");
        }
    }
}