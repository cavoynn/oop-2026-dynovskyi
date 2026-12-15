using ShopApp.Common;
using ShopApp.Interfaces;
using ShopApp.Models;

namespace ShopApp.Services;

/// <summary>
/// Узагальнені методи для роботи з товарами будь-якого типу.
/// </summary>
public static class ProductTools
{
    /// <summary>
    /// Повертає той з двох об'єктів, у якого значення, обране selector,
    /// більше (за рівності — перший).
    /// </summary>
    public static T ChooseBy<T, TKey>(T first, T second, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        ArgumentNullException.ThrowIfNull(selector);
        return selector(first).CompareTo(selector(second)) >= 0 ? first : second;
    }

    /// <summary>
    /// Опис товару. Обмеження where T : Product дає доступ до спільних
    /// властивостей базового класу для будь-якого похідного типу.
    /// </summary>
    public static string DescribeProduct<T>(T product)
        where T : Product
    {
        ArgumentNullException.ThrowIfNull(product);
        return $"{product.Name} ({typeof(T).Name}): {product.Category}, " +
               $"ціна {product.CalculatePrice():F2} грн, на складі {product.Quantity} шт.";
    }

    /// <summary>
    /// Продаж товару. Повертає результат того самого типу T,
    /// що й переданий товар, тому приведення типів не потрібне.
    /// </summary>
    public static OperationResult<T> Sell<T>(T product, int amount)
        where T : Product
    {
        try
        {
            product.RemoveProduct(amount);
            decimal cost = product.CalculatePrice() * amount;
            return OperationResult<T>.Success(product,
                $"Продано «{product.Name}» × {amount} на {cost:F2} грн");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return OperationResult<T>.Failure(Clean(ex.Message));
        }
    }

    /// <summary>
    /// Видача товару в прокат. Два обмеження: T має бути товаром
    /// і водночас реалізовувати IBorrowable.
    /// </summary>
    public static OperationResult<T> Lend<T>(T product, Customer customer)
        where T : Product, IBorrowable
    {
        try
        {
            product.Borrow(customer);
            return OperationResult<T>.Success(product,
                $"«{product.Name}» видано: {customer.Name}, " +
                $"залишок {product.Quantity} шт.");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return OperationResult<T>.Failure(Clean(ex.Message));
        }
    }

    // Прибирає службовий хвіст " (Parameter '...')" з повідомлення винятку
    private static string Clean(string message)
    {
        int cut = message.IndexOf(" (", StringComparison.Ordinal);
        return cut >= 0 ? message[..cut] : message;
    }
}
