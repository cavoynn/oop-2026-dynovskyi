using ShopApp.Models;

namespace ShopApp.Records;

/// <summary>
/// Незмінне зведення (знімок) товару на певний момент.
/// record-клас: порівняння за значенням, вираз with, ToString.
/// Brand і Description — необов'язкові (можуть бути null).
/// </summary>
public sealed record ProductSnapshot(
    string Sku,
    string Name,
    string Category,
    Money Price,
    int Quantity,
    string? Brand,
    string? Description)
{
    /// <summary>Формує зведення з наявного об'єкта товару.</summary>
    public static ProductSnapshot From(int id, Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        string? brand = product is ElectronicsProduct e ? e.Brand : null;
        return new ProductSnapshot(
            Sku: SkuCode.Create(product.Category, brand ?? product.Name, id),
            Name: product.Name,
            Category: product.Category,
            Price: new Money(product.CalculatePrice()),
            Quantity: product.Quantity,
            Brand: brand,
            Description: product.Description);
    }
}
