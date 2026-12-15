using ShopApp.Models;

namespace ShopApp.Services;

/// <summary>Власний делегат: умова перевірки товару.</summary>
public delegate bool ProductFilter(Product product);

/// <summary>
/// Набір готових умов (фабрики делегатів) та метод, що застосовує
/// передану умову до каталогу.
/// </summary>
public static class ProductFilters
{
    public static ProductFilter MaxPrice(decimal max) =>
        p => p.CalculatePrice() <= max;            // замикання: захоплено max

    public static ProductFilter InCategory(string category) =>
        p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase);

    public static ProductFilter LowStock(int threshold) =>
        p => p.Quantity < threshold;

    /// <summary>Комбінація: товар має задовольняти обидві умови.</summary>
    public static ProductFilter And(this ProductFilter first, ProductFilter second) =>
        p => first(p) && second(p);

    /// <summary>Застосовує передану умову до колекції товарів.</summary>
    public static List<Product> Apply(IEnumerable<Product> products, ProductFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        List<Product> result = new();
        foreach (Product product in products)
        {
            if (filter(product))
                result.Add(product);
        }
        return result;
    }
}
