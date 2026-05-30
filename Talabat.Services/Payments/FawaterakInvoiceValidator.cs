using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Core.Shared.Payment.FawaterkRequest;
using Talabat.core.Shared.Results;

namespace Talabat.Services.Payments
{
    public static class FawaterakInvoiceValidator
    {
        private static readonly Regex UrlPattern = new(@"^https?://", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static Result ValidateInvoice(EInvoiceRequestModel invoice)
        {
            if (invoice == null)
                return Result.Failure(new Error("Invoice.Null", "Invoice cannot be null."));

            if (string.IsNullOrWhiteSpace(invoice.CartTotal))
                return Result.Failure(new Error("Invoice.CartTotal", "CartTotal is required."));

            if (!decimal.TryParse(invoice.CartTotal, NumberStyles.Any, CultureInfo.InvariantCulture, out var cartTotal))
                return Result.Failure(new Error("Invoice.CartTotal", "CartTotal must be a valid decimal."));

            if (cartTotal <= 0)
                return Result.Failure(new Error("Invoice.CartTotal", "CartTotal must be greater than zero."));

            if (invoice.CartItems == null || invoice.CartItems.Count == 0)
                return Result.Failure(new Error("Invoice.CartItems", "At least one cart item is required."));

            var itemsSum = decimal.Zero;

            for (int i = 0; i < invoice.CartItems.Count; i++)
            {
                var item = invoice.CartItems[i];

                if (string.IsNullOrWhiteSpace(item.Name))
                    return Result.Failure(new Error("CartItem.Name", $"Item name is required at index {i}."));

                if (string.IsNullOrWhiteSpace(item.Price))
                    return Result.Failure(new Error("CartItem.Price", $"Price is required for item '{item.Name}'."));

                if (!decimal.TryParse(item.Price, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                    return Result.Failure(new Error("CartItem.Price", $"Invalid price format for item '{item.Name}'."));

                if (price < 0)
                    return Result.Failure(new Error("CartItem.Price", $"Price cannot be negative for item '{item.Name}'."));

                if (string.IsNullOrWhiteSpace(item.Quantity))
                    return Result.Failure(new Error("CartItem.Quantity", $"Quantity is required for item '{item.Name}'."));

                if (!int.TryParse(item.Quantity, NumberStyles.Any, CultureInfo.InvariantCulture, out var quantity) || quantity <= 0)
                    return Result.Failure(new Error("CartItem.Quantity", $"Invalid quantity for item '{item.Name}'."));

                itemsSum += price * quantity;
            }

            if (itemsSum > cartTotal * 2 || itemsSum < cartTotal * 0.5m)
                return Result.Failure(new Error("Invoice.Mismatch", 
                    $"Cart total discrepancy detected. Items sum: {itemsSum:F2}, Cart total: {cartTotal:F2}."));

            if (Math.Abs(itemsSum - cartTotal) > 0.01m)
                return Result.Failure(new Error("Invoice.Mismatch", 
                    $"Cart total ({cartTotal:F2}) does not match items sum ({itemsSum:F2}). Difference: {Math.Abs(itemsSum - cartTotal):F2}."));

            if (invoice.RedirectionUrls != null)
            {
                var urlValidationResult = ValidateRedirectionUrls(invoice.RedirectionUrls);
                if (urlValidationResult.IsFailure)
                    return urlValidationResult;
            }

            if (invoice.Customer == null)
                return Result.Failure(new Error("Invoice.Customer", "Customer information is required."));

            if (string.IsNullOrWhiteSpace(invoice.Customer.FirstName))
                return Result.Failure(new Error("Customer.FirstName", "Customer first name is required."));

            if (string.IsNullOrWhiteSpace(invoice.Customer.LastName))
                return Result.Failure(new Error("Customer.LastName", "Customer last name is required."));

            if (string.IsNullOrWhiteSpace(invoice.Customer.Email))
                return Result.Failure(new Error("Customer.Email", "Customer email is required."));

            if (invoice.PaymentMethodId <= 0)
                return Result.Failure(new Error("Invoice.PaymentMethodId", "Payment method ID must be greater than zero."));

            return Result.Success();
        }

        private static Result ValidateRedirectionUrls(EInvoiceRedirectionUrls urls)
        {
            if (!string.IsNullOrWhiteSpace(urls.OnSuccess) && !UrlPattern.IsMatch(urls.OnSuccess))
                return Result.Failure(new Error("URL.Invalid", "Success URL must be an absolute URL starting with http:// or https://."));

            if (!string.IsNullOrWhiteSpace(urls.OnFailure) && !UrlPattern.IsMatch(urls.OnFailure))
                return Result.Failure(new Error("URL.Invalid", "Failure URL must be an absolute URL starting with http:// or https://."));

            if (!string.IsNullOrWhiteSpace(urls.OnPending) && !UrlPattern.IsMatch(urls.OnPending))
                return Result.Failure(new Error("URL.Invalid", "Pending URL must be an absolute URL starting with http:// or https://."));

            return Result.Success();
        }
    }
}
