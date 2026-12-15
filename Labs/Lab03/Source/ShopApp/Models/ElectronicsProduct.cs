namespace ShopApp.Models;

/// <summary>
/// Електроніка. Базова гарантія 12 місяців входить у ціну,
/// кожні додаткові 12 місяців гарантії збільшують ціну на 5 %.
/// </summary>
public class ElectronicsProduct : Product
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
}
