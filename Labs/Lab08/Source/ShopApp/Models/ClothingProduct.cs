using ShopApp.Interfaces;

namespace ShopApp.Models;

/// <summary>
/// Одяг. Має розмір і може брати участь у розпродажі
/// зі знижкою від 0 до 70 %.
/// </summary>
public class ClothingProduct : Product, IBorrowable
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

    // ---- IBorrowable: видача одягу в прокат ----

    /// <summary>Вартість доби прокату одягу — 10 % від ціни товару.</summary>
    public const decimal RentalRatePerDay = 0.10m;

    private RentalRecord? _rental;   // композиція: товар містить запис про видачу

    public bool IsBorrowed => _rental is not null;

    public Customer? Borrower => _rental?.Customer;

    public decimal CalculateRentalPrice(int days)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(days), "Кількість днів має бути більшою за нуль.");
        return Math.Round(CalculatePrice() * RentalRatePerDay * days, 2);
    }

    public void Borrow(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        if (IsBorrowed)
            throw new InvalidOperationException(
                $"«{Name}» уже видано покупцю {Borrower!.Name}.");
        RemoveProduct(1);   // одиниця товару покидає склад
        _rental = new RentalRecord(customer, DateTime.Now);
    }

    public void Return()
    {
        if (!IsBorrowed)
            throw new InvalidOperationException($"«{Name}» не було видано.");
        AddProduct(1);      // одиниця повертається на склад
        _rental = null;
    }
}
