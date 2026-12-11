namespace CSharpDB_AT.Services;

public class ReservationService
{
    public decimal CalculateTotal(int days, int dailyPriceInCents)
    {
        Func<int, int, decimal> calculate = (quantity, price) =>
            quantity * (price / 100m);

        return calculate(days, dailyPriceInCents);
    }
}