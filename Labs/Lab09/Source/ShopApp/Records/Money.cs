namespace ShopApp.Records;

/// <summary>
/// Цінове значення — невеликий незмінний тип значення.
/// readonly record struct: копіюється разом зі значенням,
/// порівнюється за полями, не потребує виділення пам'яті в купі.
/// </summary>
public readonly record struct Money
{
    public Money(decimal amount, string currency = "UAH")
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Сума не може бути від'ємною.");
        Amount = decimal.Round(amount, 2);
        Currency = currency;
    }

    public decimal Amount { get; }

    public string Currency { get; }

    public static Money Zero => new(0);

    public Money ApplyDiscount(int percent) =>
        new(Amount * (100 - percent) / 100m, Currency);

    public static Money operator +(Money a, Money b) =>
        a.Currency == b.Currency
            ? new Money(a.Amount + b.Amount, a.Currency)
            : throw new InvalidOperationException("Різні валюти.");

    public static Money operator *(Money a, int quantity) =>
        new(a.Amount * quantity, a.Currency);

    public override string ToString() =>
        Currency == "UAH" ? $"{Amount:F2} грн" : $"{Amount:F2} {Currency}";
}
