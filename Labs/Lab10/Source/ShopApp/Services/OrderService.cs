using ShopApp.Common;
using ShopApp.Exceptions;
using ShopApp.Models;

namespace ShopApp.Services;

/// <summary>
/// Сервіс оформлення замовлень. Оформлення атомарне: або списуються
/// всі позиції, або залишки не змінюються взагалі.
/// </summary>
public class OrderService
{
    private readonly List<Order> _orders = new();
    private int _lastNumber;

    public IReadOnlyList<Order> Orders => _orders;

    /// <summary>Ознака, що зараз виконується оформлення.</summary>
    public bool IsProcessing { get; private set; }

    /// <summary>
    /// Оформлює замовлення. Викидає ArgumentException (некоректні дані)
    /// або InsufficientStockException (не вистачає товару).
    /// </summary>
    public Order PlaceOrder(Customer customer,
                            IEnumerable<(Product Product, int Quantity)> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        // 1. Перевірка даних: конструктори Order та OrderLine перевіряють аргументи
        Order order = new(customer,
                          items.Select(i => new OrderLine(i.Product, i.Quantity)));

        // 2. Перевірка залишків ДО будь-яких змін
        //    (однаковий товар у кількох рядках сумується)
        foreach (var group in order.Lines.GroupBy(l => l.Product))
        {
            int requested = group.Sum(l => l.Quantity);
            if (requested > group.Key.Quantity)
                throw new InsufficientStockException(group.Key.Name, requested,
                                                     group.Key.Quantity);
        }

        // 3. Списання зі збереженням знімка для відкату
        Dictionary<Product, int> before = order.Lines
            .Select(l => l.Product)
            .Distinct()
            .ToDictionary(p => p, p => p.Quantity);
        try
        {
            foreach ((Product product, int quantity) in order.Lines)
                product.RemoveProduct(quantity);
        }
        catch
        {
            Rollback(before);
            throw;   // повторне передавання: причину вирішує викликач
        }

        order.Confirm(++_lastNumber);
        _orders.Add(order);
        return order;
    }

    /// <summary>
    /// Межа оброблення помилок: очікувані ситуації перетворюються на
    /// зрозумілий OperationResult, неочікувані — передаються далі.
    /// </summary>
    public OperationResult<Order> TryPlaceOrder(Customer customer,
                                                IEnumerable<(Product, int)> items)
    {
        IsProcessing = true;
        try
        {
            Order order = PlaceOrder(customer, items);
            return OperationResult<Order>.Success(order,
                $"Замовлення №{order.Number} ({customer.Name}) " +
                $"на {order.Total:F2} грн оформлено");
        }
        catch (InsufficientStockException ex)
        {
            return OperationResult<Order>.Failure(
                $"Недостатній залишок: «{ex.ProductName}» — бракує {ex.Shortage} шт. " +
                $"(є {ex.Available}, замовлено {ex.Requested})");
        }
        catch (ArgumentException ex)   // також ArgumentNull/ArgumentOutOfRange
        {
            return OperationResult<Order>.Failure(
                $"Некоректні дані ({ex.GetType().Name}, параметр «{ex.ParamName}»)");
        }
        finally
        {
            IsProcessing = false;   // виконується завжди, навіть при неочікуваній помилці
        }
    }

    private static void Rollback(Dictionary<Product, int> before)
    {
        foreach ((Product product, int quantity) in before)
        {
            int missing = quantity - product.Quantity;
            if (missing > 0)
                product.AddProduct(missing);
        }
    }
}
