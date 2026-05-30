using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Core.Shared.Payment.FawaterkRequest;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Services.contract;

namespace Talabat.Services.Payments
{
    public class FawaterakInvoiceBuilder
    {
        private readonly ITaxCalculator _taxCalculator;

        public FawaterakInvoiceBuilder(ITaxCalculator taxCalculator)
        {
            _taxCalculator = taxCalculator ?? throw new ArgumentNullException(nameof(taxCalculator));
        }

        public EInvoiceRequestModel BuildFromOrder(
            Order order,
            int paymentMethodId,
            EInvoiceRedirectionUrls? redirectionUrls = null)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (paymentMethodId <= 0)
                throw new ArgumentException("Payment method ID must be greater than zero.", nameof(paymentMethodId));

            var cartItems = new List<CartItemModel>();
            var itemsSubtotal = decimal.Zero;

            foreach (var item in order.Items)
            {
                var itemTotal = item.Price * item.Quantity;
                itemsSubtotal += itemTotal;

                cartItems.Add(new CartItemModel
                {
                    Name = item.ItemOrdered.ProductName,
                    Price = item.Price.ToString("F2", CultureInfo.InvariantCulture),
                    Quantity = item.Quantity.ToString()
                });
            }

            var shippingCost = order.DeliveryMethod?.Cost ?? decimal.Zero;

            if (shippingCost > 0)
            {
                cartItems.Add(new CartItemModel
                {
                    Name = order.DeliveryMethod!.ShortName,
                    Price = shippingCost.ToString("F2", CultureInfo.InvariantCulture),
                    Quantity = "1"
                });
            }

            var tax = _taxCalculator.CalculateTax(itemsSubtotal, shippingCost);

            if (tax > 0)
            {
                cartItems.Add(new CartItemModel
                {
                    Name = "Taxes & Fees",
                    Price = tax.ToString("F2", CultureInfo.InvariantCulture),
                    Quantity = "1"
                });
            }

            var cartTotal = itemsSubtotal + shippingCost + tax;

            return new EInvoiceRequestModel
            {
                PaymentMethodId = paymentMethodId,
                CartTotal = cartTotal.ToString("F2", CultureInfo.InvariantCulture),
                Currency = "EGP",
                Customer = new CustomerModel
                {
                    FirstName = order.ShippingAddress.FirstName,
                    LastName = order.ShippingAddress.LastName,
                    Email = order.UserEmail
                },
                CartItems = cartItems,
                RedirectionUrls = redirectionUrls
            };
        }
    }
}
