using Core.Shared.Payment.FawaterkRequest;
using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.Services.Payments.Mappers
{
    public class EInvoiceRequestModelFactory
    {
        public EInvoiceRequestModel CreateFromOrder(Order order, int paymentMethodId, EInvoiceRedirectionUrls? redirectionUrls = null)
        {
            var cartItems = order.Items.Select(item => new CartItemModel
            {
                Name = item.ItemOrdered.ProductName,
                Price = item.Price.ToString("F2"),
                Quantity = item.Quantity.ToString()
            }).ToList();

            var customer = new CustomerModel
            {
                FirstName = order.ShippingAddress.FirstName,
                LastName = order.ShippingAddress.LastName,
                Email = order.UserEmail
            };

            return new EInvoiceRequestModel
            {
                PaymentMethodId = paymentMethodId,
                CartTotal = order.GetTotal().ToString("F2"),
                Currency = "EGP",
                Customer = customer,
                CartItems = cartItems,
                RedirectionUrls = redirectionUrls
            };
        }
    }
}
