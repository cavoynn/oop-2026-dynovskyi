using ShopApp.Events;

namespace ShopApp.Models;

/// <summary>
/// Абстрактний базовий клас товару. Містить спільні для всіх товарів дані
/// (назва, базова ціна, залишок) та поведінку (облік залишку, розрахунок ціни).
/// Конкретні види товарів описуються похідними класами.
/// </summary>
public abstract class Product
{
    private string _name = string.Empty;
    private decimal _price;

    protected Product(string name, decimal price, int quantity = 0)
    {
        Name = name;
        Price = price;

        if (quantity < 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity), "Початкова кількість не може бути від'ємною.");
        Quantity = quantity;
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Назва товару не може бути порожньою.", nameof(Name));
            _name = value.Trim();
        }
    }

    /// <summary>Базова ціна товару (без націнок і знижок).</summary>
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(Price), "Ціна не може бути від'ємною.");
            _price = value;
        }
    }

    /// <summary>Необов'язковий опис товару (null — опису немає).</summary>
    public string? Description { get; set; }

    /// <summary>Категорія визначається типом товару, тому вона абстрактна.</summary>
    public abstract string Category { get; }

    public int Quantity { get; private set; }

    /// <summary>Подія: залишок товару на складі змінився.</summary>
    public event EventHandler<StockChangedEventArgs>? StockChanged;

    public bool IsInStock => Quantity > 0;

    /// <summary>
    /// Підсумкова ціна продажу однієї одиниці. Базова реалізація повертає
    /// базову ціну; похідні класи перевизначають її за власними правилами.
    /// </summary>
    public virtual decimal CalculatePrice() => Price;

    /// <summary>Вартість усього залишку товару на складі.</summary>
    public decimal CalculateStockValue() => CalculatePrice() * Quantity;

    /// <summary>Специфічні характеристики конкретного виду товару.</summary>
    public abstract string GetDetails();

    /// <summary>Повна інформація про товар.</summary>
    public virtual string GetInfo() =>
        $"[{Category}] {Name}: {GetDetails()}; " +
        $"базова ціна {Price:F2} грн, до сплати {CalculatePrice():F2} грн, " +
        $"на складі {Quantity} шт.";

    public void AddProduct(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Кількість для додавання має бути більшою за нуль.");
        ChangeQuantity(Quantity + amount);
    }

    public void RemoveProduct(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Кількість для списання має бути більшою за нуль.");
        if (amount > Quantity)
            throw new InvalidOperationException(
                $"Недостатньо товару «{Name}»: на складі {Quantity} шт., " +
                $"потрібно {amount} шт.");
        ChangeQuantity(Quantity - amount);
    }

    /// <summary>Змінює залишок і повідомляє підписників.</summary>
    private void ChangeQuantity(int newQuantity)
    {
        int oldQuantity = Quantity;
        Quantity = newQuantity;
        OnStockChanged(new StockChangedEventArgs(this, oldQuantity, newQuantity));
    }

    protected virtual void OnStockChanged(StockChangedEventArgs e) =>
        StockChanged?.Invoke(this, e);

    public override string ToString() => GetInfo();
}
