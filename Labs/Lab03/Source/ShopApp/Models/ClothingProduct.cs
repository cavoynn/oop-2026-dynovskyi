namespace ShopApp.Models;

/// <summary>
/// Одяг. Має розмір і може брати участь у розпродажі
/// зі знижкою від 0 до 70 %.
/// </summary>
public class ClothingProduct : Product
{
    private static readonly string[] AllowedSizes = ["XS", "S", "M", "L", "XL", "XXL"];

    private string _size = "M";
    private int _discountPercent;

    public ClothingProduct(string name, decimal price, string size,
                           int discountPercent = 0, int quantity = 0)
        : base(name, price, quantity)
    {
        Size = size;
        DiscountPercent = discountPercent;
    }

    public override string Category => "Одяг";

    public string Size
    {
        get => _size;
        set
        {
            string normalized = (value ?? string.Empty).Trim().ToUpperInvariant();
            if (!AllowedSizes.Contains(normalized))
                throw new ArgumentException(
                    $"Невідомий розмір. Допустимі: {string.Join(", ", AllowedSizes)}.",
                    nameof(Size));
            _size = normalized;
        }
    }

    public int DiscountPercent
    {
        get => _discountPercent;
        set
        {
            if (value < 0 || value > 70)
                throw new ArgumentOutOfRangeException(
                    nameof(DiscountPercent), "Знижка має бути в межах від 0 до 70 %.");
            _discountPercent = value;
        }
    }

    public override decimal CalculatePrice() =>
        Math.Round(base.CalculatePrice() * (100 - DiscountPercent) / 100m, 2);

    public override string GetDetails() =>
        DiscountPercent > 0
            ? $"розмір {Size}, розпродаж −{DiscountPercent} %"
            : $"розмір {Size}";
}
