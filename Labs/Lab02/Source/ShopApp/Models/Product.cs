namespace ShopApp.Models;

/// <summary>
/// Товар інтернет-магазину. Внутрішній стан закритий і змінюється
/// лише через властивості з перевіркою та методи AddProduct/RemoveProduct.
/// </summary>
public class Product
{
    private string _name = string.Empty;
    private string _category = string.Empty;
    private decimal _price;

    public Product(string name, decimal price, string category, int quantity = 0)
    {
        Name = name;
        Price = price;
        Category = category;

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

    public string Category
    {
        get => _category;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Категорія товару не може бути порожньою.", nameof(Category));
            _category = value.Trim();
        }
    }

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

    /// <summary>Кількість на складі. Змінюється лише методами класу.</summary>
    public int Quantity { get; private set; }

    public bool IsInStock => Quantity > 0;

    /// <summary>Надходження товару на склад.</summary>
    public void AddProduct(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Кількість для додавання має бути більшою за нуль.");
        Quantity += amount;
    }

    /// <summary>Списання товару зі складу.</summary>
    public void RemoveProduct(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Кількість для списання має бути більшою за нуль.");
        if (amount > Quantity)
            throw new InvalidOperationException(
                $"Недостатньо товару «{Name}»: на складі {Quantity} шт., " +
                $"потрібно {amount} шт.");
        Quantity -= amount;
    }

    public override string ToString() =>
        $"{Name} – {Price:F2} грн, категорія: {Category}, на складі: {Quantity} шт.";
}
