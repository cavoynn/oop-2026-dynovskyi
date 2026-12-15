using ShopApp.Models;

namespace ShopApp.Records;

/// <summary>Класифікація товарів і контактів за допомогою pattern matching.</summary>
public static class ProductClassifier
{
    /// <summary>Категоризація за ціною та залишком.</summary>
    public static string ByPriceAndStock(ProductSnapshot p) => p switch
    {
        { Quantity: 0 } => "немає в наявності",
        { Price.Amount: >= 10_000m, Quantity: < 5 } => "преміум, закінчується",
        { Price.Amount: >= 10_000m } => "преміум",
        { Price.Amount: < 100m, Quantity: >= 20 } => "бюджетний, великий запас",
        { Price.Amount: < 100m } => "бюджетний",
        { Quantity: < 5 } => "середній, закінчується",
        _ => "середній"
    };

    /// <summary>Особливості товару за його типом (type + property patterns).</summary>
    public static string Highlight(Product product) => product switch
    {
        ElectronicsProduct { WarrantyMonths: > ElectronicsProduct.BaseWarrantyMonths } e
            => $"розширена гарантія {e.WarrantyMonths} міс.",
        ElectronicsProduct => "стандартна гарантія",
        FoodProduct { IsExpiringSoon: true } f => $"знижка, лишилось {f.DaysLeft} дн.",
        FoodProduct => "свіжий",
        ClothingProduct { DiscountPercent: > 0 } c => $"розпродаж −{c.DiscountPercent} %",
        ClothingProduct => "без знижки",
        _ => "—"
    };

    /// <summary>Безпечний вибір контакту покупця (tuple pattern з null).</summary>
    public static string ContactOf(Customer customer) =>
        (customer.Email, customer.Phone) switch
    {
        ({ } email, { } phone) => $"{email}, {phone}",
        ({ } email, null) => email,
        (null, { Length: > 0 } phone) => phone,
        _ => "контакт не вказано"
    };
}
