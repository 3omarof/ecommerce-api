namespace Talabat.core.Services.contract
{
    public interface ITaxCalculator
    {
        decimal CalculateTax(decimal subtotal, decimal shippingCost);
    }
}
