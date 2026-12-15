using ShopApp.Interfaces;

namespace ShopApp.Models;

/// <summary>
/// Електроніка. Базова гарантія 12 місяців входить у ціну,
/// кожні додаткові 12 місяців гарантії збільшують ціну на 5 %.
/// </summary>
public class ElectronicsProduct : Product, IBorrowable
{
    public const int BaseWarrantyMonths = 12;
    private const decimal ExtraYearRate = 0.05m;

    private int _warrantyMonths;

    public ElectronicsProduct(string name, decimal price, string brand,
                              int warrantyMonths = BaseWarrantyMonths, int quantity = 0)
        : base(name, price, quantity)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Бренд не може бути порожнім.", nameof(brand));
        Brand = brand.Trim();
        WarrantyMonths = warrantyMonths;
    }

    public override string Category => "Електроніка";

    public string Brand { get; }

    public int WarrantyMonths
    {
        get => _warrantyMonths;
        set
        {
            if (value < BaseWarrantyMonths || value > 60 || value % 12 != 0)
                throw new ArgumentOutOfRangeException(nameof(WarrantyMonths),
                    "Гарантія має бути кратною 12 місяцям, від 12 до 60.");
            _warrantyMonths = value;
        }
    }

    public override decimal CalculatePrice()
    {
        int extraYears = (WarrantyMonths - BaseWarrantyMonths) / 12;
        decimal price = base.CalculatePrice() * (1 + ExtraYearRate * extraYears);
        return Math.Round(price, 2);
    }

    public override string GetDetails() =>
        $"бренд {Brand}, гарантія {WarrantyMonths} міс.";

    // ---- IBorrowable: видача техніки на тест-драйв ----

    /// <summary>Вартість доби тест-драйву — 3 % від ціни товару.</summary>
    public const decimal RentalRatePerDay = 0.03m;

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
