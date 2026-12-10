using CSharpDB_AT.Delegates;

namespace CSharpDB_AT.Services;

public class DiscountService
{
    public decimal CalculateDiscount(decimal preco)
    {
        CalculateDelegate calculate = price => price * 0.90m;

        return calculate(preco);
    }
}