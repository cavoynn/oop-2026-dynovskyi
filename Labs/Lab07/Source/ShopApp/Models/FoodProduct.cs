namespace ShopApp.Models;

/// <summary>
/// Продукти харчування. Мають термін придатності: якщо до його завершення
/// лишилося 3 дні або менше, товар продається зі знижкою 30 %.
/// </summary>
public class FoodProduct : Product
{
    public const int DiscountDays = 3;
    private const decimal ExpiringDiscount = 0.30m;

    public FoodProduct(string name, decimal price, DateOnly expirationDate,
                       int quantity = 0)
        : base(name, price, quantity)
    {
        if (expirationDate < Today)
            throw new ArgumentException(
                "Не можна додати товар із простроченим терміном придатності.",
                nameof(expirationDate));
        ExpirationDate = expirationDate;
    }

    public override string Category => "Продукти харчування";

    public DateOnly ExpirationDate { get; }

    public int DaysLeft => ExpirationDate.DayNumber - Today.DayNumber;

    public bool IsExpiringSoon => DaysLeft <= DiscountDays;

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public override decimal CalculatePrice()
    {
        decimal price = base.CalculatePrice();
        if (IsExpiringSoon)
            price *= 1 - ExpiringDiscount;
        return Math.Round(price, 2);
    }

    public override string GetDetails() =>
        $"придатний ще {DaysLeft} дн." + (IsExpiringSoon ? " (знижка 30 %)" : "");
}
