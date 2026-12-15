namespace ShopApp.Models;

/// <summary>Коротке представлення товару для каталогу (результат Select).</summary>
public record ProductView(string Name, decimal Price, string Category);

/// <summary>Агреговані показники однієї категорії (результат GroupBy).</summary>
public record CategoryStats(
    string Category,
    int Count,
    decimal AveragePrice,
    decimal MinPrice,
    decimal MaxPrice,
    int TotalStock);
