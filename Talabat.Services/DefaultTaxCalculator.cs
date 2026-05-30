using Talabat.core.Services.contract;

namespace Talabat.Services
{
    public class DefaultTaxCalculator : ITaxCalculator
    {
        public decimal CalculateTax(decimal subtotal, decimal shippingCost)
        {
            return subtotal * 0.10m;
        }
    }
}