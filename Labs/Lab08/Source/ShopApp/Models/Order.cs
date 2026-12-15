namespace ShopApp.Models;

/// <summary>Рядок замовлення: товар і кількість.</summary>
public record OrderLine(Product Product, int Quantity);

/// <summary>Замовлення покупця.</summary>
public class Order
{
    private static int _lastNumber;

    public Order(Customer customer, IEnumerable<OrderLine> lines)
    {
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        Lines = lines.ToList();
        if (Lines.Count == 0)
            throw new ArgumentException("Замовлення не може бути порожнім.", nameof(lines));
        Number = ++_lastNumber;
    }

    public int Number { get; }

    public Customer Customer { get; }

    public IReadOnlyList<OrderLine> Lines { get; }

    public int TotalUnits => Lines.Sum(l => l.Quantity);

    /// <summary>Сума замовлення за переданим правилом розрахунку.</summary>
    public decimal CalculateTotal(Func<Order, decimal> calculator) => calculator(this);
}
