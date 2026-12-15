using ShopApp.Common;

namespace ShopApp.Models;

/// <summary>
/// Кошик покупця. Товари зберігаються у List&lt;Product&gt; (одна одиниця —
/// один елемент), а Stack&lt;Product&gt; дозволяє скасувати останні додавання.
/// </summary>
public class ShoppingCart
{
    private readonly List<Product> _items = new();
    private readonly Stack<Product> _history = new();

    public ShoppingCart(Customer customer)
    {
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
    }

    public Customer Customer { get; }

    public IReadOnlyList<Product> Items => _items;

    public int Count => _items.Count;

    public bool IsEmpty => _items.Count == 0;

    public decimal Total => _items.Sum(p => p.CalculatePrice());

    public void Add(Product product, int amount = 1)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Кількість має бути більшою за нуль.");

        int inCart = _items.Count(p => p == product);
        if (inCart + amount > product.Quantity)
            throw new InvalidOperationException(
                $"На складі лише {product.Quantity} шт. «{product.Name}», " +
                $"у кошику вже {inCart}.");

        for (int i = 0; i < amount; i++)
        {
            _items.Add(product);
            _history.Push(product);
        }
    }

    public bool Remove(Product product) => _items.Remove(product);

    /// <summary>Скасовує останнє додавання (LIFO).</summary>
    public Product? UndoLast()
    {
        while (_history.TryPop(out Product? last))
        {
            if (_items.Remove(last))
                return last;
        }
        return null;
    }

    /// <summary>Рядки кошика: товар, кількість, сума.</summary>
    public IEnumerable<(Product Product, int Quantity, decimal Sum)> GetLines()
    {
        foreach (IGrouping<Product, Product> group in _items.GroupBy(p => p))
        {
            int quantity = group.Count();
            yield return (group.Key, quantity, group.Key.CalculatePrice() * quantity);
        }
    }

    /// <summary>Оформлення: списує товари зі складу та очищує кошик.</summary>
    public OperationResult<decimal> Checkout()
    {
        if (IsEmpty)
            return OperationResult<decimal>.Failure("Кошик порожній.");

        var lines = GetLines().ToList();
        foreach (var line in lines)
        {
            if (line.Quantity > line.Product.Quantity)
                return OperationResult<decimal>.Failure(
                    $"Недостатньо «{line.Product.Name}» на складі.");
        }

        decimal total = Total;
        foreach (var line in lines)
            line.Product.RemoveProduct(line.Quantity);

        _items.Clear();
        _history.Clear();
        return OperationResult<decimal>.Success(total,
            $"Замовлення {Customer.Name} оформлено на {total:F2} грн");
    }
}
