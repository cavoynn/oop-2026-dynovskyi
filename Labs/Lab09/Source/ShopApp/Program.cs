using System.Text;
using ShopApp.Models;
using ShopApp.Records;
using ShopApp.Services;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

ProductContainer<Product> catalog = new();
Product[] initial =
[
    new ElectronicsProduct("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Lenovo", 12, 3)
        { Description = "15,6\", Ryzen 7, 16 ГБ RAM" },
    new ElectronicsProduct("Смартфон Samsung Galaxy A55", 15999m, "Samsung", 36, 8),
    new ElectronicsProduct("Павербанк Xiaomi 20000 mAh", 1199m, "Xiaomi", 12, 25),
    new FoodProduct("Йогурт полуничний, 0,5 л", 54.90m, today.AddDays(2), 40),
    new FoodProduct("Кава в зернах Lavazza, 1 кг", 899m, today.AddDays(180), 0)
        { Description = "100 % арабіка" },
    new ClothingProduct("Куртка зимова", 2899m, "M", 25, 4),
    new ClothingProduct("Футболка базова", 399m, "L", quantity: 15),
];
foreach (Product product in initial)
    catalog.Add(product);

// 1. record ProductSnapshot і record struct Money
Console.WriteLine("=== 1. Зведення товарів (record ProductSnapshot) ===");
ProductSnapshot[] snapshots = catalog.Items
    .Select(pair => ProductSnapshot.From(pair.Key, pair.Value))
    .ToArray();
foreach (ProductSnapshot s in snapshots)
    Console.WriteLine($"{s.Sku}  {s.Name,-30} {s.Price,13}  {s.Quantity,3} шт.");

Console.WriteLine("\nToString(), згенерований для record:");
Console.WriteLine(snapshots[1]);

Console.WriteLine("\n=== Копіювання через with та порівняння за значенням ===");
ProductSnapshot original = snapshots[1];
ProductSnapshot copy = original with { };
ProductSnapshot cheaper = original with { Price = original.Price.ApplyDiscount(10) };
Console.WriteLine($"copy == original: {copy == original}, " +
                  $"ReferenceEquals: {ReferenceEquals(copy, original)}");
Console.WriteLine($"cheaper: {cheaper.Price} (оригінал: {original.Price}), " +
                  $"cheaper == original: {cheaper == original}");

Console.WriteLine("\n=== Тип значення vs тип посилання ===");
Money a = new(100m);
Money b = a;                       // копіюється значення
b = b + new Money(50m);
Console.WriteLine($"Money:   a = {a}, b = {b}  → a не змінилася (record struct)");
bool sameValue = new Money(100m) == new Money(100m);
Console.WriteLine($"new Money(100) == new Money(100): {sameValue}");
Product phone = catalog[2];
Product sameRef = phone;           // копіюється посилання
sameRef.Price = 14999m;
Console.WriteLine($"Product: phone.Price = {phone.Price:F2} після зміни через sameRef " +
                  "(клас — спільний об'єкт)");
Console.WriteLine($"Money × 3: {new Money(54.90m) * 3}");

// 2. Nullable reference types
Console.WriteLine("\n=== 2. Необов'язкові дані (nullable) ===");
foreach (ProductSnapshot s in snapshots[..3])
{
    string brand = s.Brand ?? "без бренду";
    string description = s.Description is { Length: > 0 } d ? d : "опис відсутній";
    Console.WriteLine($"{s.Name}: бренд — {brand}; {description}; " +
                      $"довжина опису: {s.Description?.Length ?? 0}");
}

Customer[] customers =
[
    new("Андрій Шевченко") { Email = "andrii@example.com", Phone = "+380501112233" },
    new("Марія Бондаренко") { Phone = "+380671234567" },
    new("Олег Ткачук") { Email = "oleg@example.com" },
    new("Ірина Мельник") { Email = "   " },     // порожній рядок → null
];
foreach (Customer c in customers)
    Console.WriteLine($"{c.Name,-18} контакт: {ProductClassifier.ContactOf(c)}");
try
{
    customers[0].Email = "не-email";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"[ПОМИЛКА] {ex.Message[..ex.Message.IndexOf('.')]}");
}

// 3. Pattern matching
Console.WriteLine("\n=== 3. Категоризація за ціною й залишком (switch + patterns) ===");
foreach (ProductSnapshot s in snapshots)
    Console.WriteLine($"{s.Name,-30} {ProductClassifier.ByPriceAndStock(s)}");

Console.WriteLine("\n=== Особливості за типом товару ===");
foreach (Product p in catalog.Items.Values)
    Console.WriteLine($"{p.Name,-30} {ProductClassifier.Highlight(p)}");

// Індекси та діапазони для SKU
Console.WriteLine("\n=== Розбір SKU (індекси ^ та діапазони ..) ===");
string sku = snapshots[^1].Sku;
Console.WriteLine($"SKU останнього товару: {sku}");
Console.WriteLine($"  категорія [..2]: {SkuCode.CategoryCode(sku)}");
Console.WriteLine($"  префікс [(i+1)..j]: {SkuCode.Prefix(sku)}");
Console.WriteLine($"  номер [^6..]: {SkuCode.Number(sku)}");
Console.WriteLine($"  останній символ [^1]: {SkuCode.LastChar(sku)}");

Console.WriteLine("\nГраничні випадки:");
foreach (string code in new[] { "CL", "X", "", "EL-ABC-12" })
{
    string number = SkuCode.Number(code)?.ToString() ?? "null";
    string last = SkuCode.LastChar(code)?.ToString() ?? "null";
    Console.WriteLine($"  \"{code}\" → категорія {SkuCode.CategoryCode(code)}, " +
                      $"номер {number}, останній символ {last}");
}

Console.WriteLine("\n=== Діапазони масиву зведень ===");
Console.WriteLine($"Перші два:  {string.Join("; ", snapshots[..2].Select(s => s.Name))}");
Console.WriteLine($"Останні два: {string.Join("; ", snapshots[^2..].Select(s => s.Name))}");
Console.WriteLine($"Середина [2..^2]: {snapshots[2..^2].Length} елементи");
ProductSnapshot[] empty = [];
ProductSnapshot[] firstTwo = empty[..Math.Min(2, empty.Length)];
string lastName = empty is [.., var lastItem] ? lastItem.Name : "немає";
Console.WriteLine($"Порожній масив: перші два → {firstTwo.Length} ел., останній → {lastName}");
