namespace ShopApp.Models;

/// <summary>Рядок замовлення: товар і кількість (перевіряються при створенні).</summary>
public sealed record OrderLine
{
    public OrderLine(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        Product = product;
        Quantity = quantity;
    }

    public Product Product { get; }

    public int Quantity { get; }

    public void Deconstruct(out Product product, out int quantity) =>
        (product, quantity) = (Product, Quantity);
}

/// <summary>Замовлення покупця. Інваріант: покупець задано, є хоча б один рядок.</summary>
public class Order
{
    public Order(Customer customer, IEnumerable<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(lines);
        List<OrderLine> list = lines.ToList();
        if (list.Count == 0)
            throw new ArgumentException("Замовлення не може бути порожнім.", nameof(lines));
        if (list.Any(l => l is null))
            throw new ArgumentException(
                "Рядок замовлення не може бути null.", nameof(lines));

        Customer = customer;
        Lines = list;
    }

    /// <summary>Номер; 0 — замовлення ще не підтверджене.</summary>
    public int Number { get; private set; }

    public bool IsConfirmed => Number > 0;

    /// <summary>Номер присвоюється лише успішно оформленому замовленню.</summary>
    internal void Confirm(int number)
    {
        if (IsConfirmed)
            throw new InvalidOperationException($"Замовлення вже має номер {Number}.");
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);
        Number = number;
    }

    public Customer Customer { get; }

    public IReadOnlyList<OrderLine> Lines { get; }

    public int TotalUnits => Lines.Sum(l => l.Quantity);

    public decimal Total => Lines.Sum(l => l.Product.CalculatePrice() * l.Quantity);

    /// <summary>Сума замовлення за переданим правилом розрахунку.</summary>
    public decimal CalculateTotal(Func<Order, decimal> calculator) => calculator(this);
}
