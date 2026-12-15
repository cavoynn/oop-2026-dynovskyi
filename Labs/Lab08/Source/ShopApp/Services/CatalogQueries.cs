using ShopApp.Models;

namespace ShopApp.Services;

/// <summary>
/// LINQ-запити до каталогу товарів. Методи приймають і повертають
/// IEnumerable, тому самі запити виконуються відкладено.
/// </summary>
public static class CatalogQueries
{
    /// <summary>
    /// Фільтрація за діапазоном ціни та (необов'язково) категорією,
    /// сортування за ціною, а за однакової ціни — за назвою.
    /// </summary>
    public static IEnumerable<Product> FilterByPrice(IEnumerable<Product> products,
                                                     decimal minPrice, decimal maxPrice,
                                                     string? category = null) =>
        products
            .Where(p => p.CalculatePrice() >= minPrice && p.CalculatePrice() <= maxPrice)
            .Where(p => category is null ||
                        p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.CalculatePrice())
            .ThenBy(p => p.Name);

    /// <summary>Проєкція каталогу в об'єкти ProductView.</summary>
    public static IEnumerable<ProductView> ToViews(IEnumerable<Product> products) =>
        products.Select(p => new ProductView(p.Name, p.CalculatePrice(), p.Category));

    /// <summary>Групування за категорією з агрегуванням у кожній групі.</summary>
    public static IEnumerable<CategoryStats> GetCategoryStats(
        IEnumerable<Product> products) =>
        products
            .GroupBy(p => p.Category)
            .Select(g => new CategoryStats(
                Category: g.Key,
                Count: g.Count(),
                AveragePrice: Math.Round(g.Average(p => p.CalculatePrice()), 2),
                MinPrice: g.Min(p => p.CalculatePrice()),
                MaxPrice: g.Max(p => p.CalculatePrice()),
                TotalStock: g.Sum(p => p.Quantity)))
            .OrderByDescending(s => s.Count)
            .ThenBy(s => s.Category);

    /// <summary>Той самий фільтр, записаний запитним синтаксисом LINQ.</summary>
    public static IEnumerable<ProductView> CheapInStock(IEnumerable<Product> products,
                                                        decimal maxPrice) =>
        from p in products
        let price = p.CalculatePrice()
        where p.IsInStock && price <= maxPrice
        orderby p.Category, price descending
        select new ProductView(p.Name, price, p.Category);
}
