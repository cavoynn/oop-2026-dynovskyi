using System.Text;
using ShopApp.Models;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

// 1. Поліморфна колекція: різні види товарів зберігаються як Product
List<Product> catalog =
[
    new ElectronicsProduct("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Lenovo", 12, 5),
    new ElectronicsProduct("Смартфон Samsung Galaxy A55", 15999.00m, "Samsung", 36, 8),
    new FoodProduct("Сир твердий «Звенигора», 1 кг", 389.00m, today.AddDays(30), 20),
    new FoodProduct("Йогурт полуничний, 0,5 л", 54.90m, today.AddDays(2), 40),
    new ClothingProduct("Куртка зимова", 2899.00m, "L", discountPercent: 25, quantity: 6),
    new ClothingProduct("Футболка базова", 399.00m, "m", quantity: 15),
];

Customer customer = new("Андрій Шевченко");

Console.WriteLine("=== Каталог товарів ===");
PrintCatalog(catalog);

// 2. Розрахунок вартості через посилання на базовий клас
Console.WriteLine("\n=== Вартість залишків за категоріями ===");
foreach (string category in catalog.Select(p => p.Category).Distinct())
{
    decimal sum = catalog.Where(p => p.Category == category)
                         .Sum(p => p.CalculateStockValue());
    Console.WriteLine($"{category,-20} {sum,12:F2} грн");
}
decimal total = catalog.Sum(p => p.CalculateStockValue());
Console.WriteLine($"{"Разом",-20} {total,12:F2} грн");

// 3. Одна змінна базового типу — різна поведінка залежно від реального об'єкта
Console.WriteLine("\n=== Покупка ===");
Product item = catalog[1];   // реальний тип: ElectronicsProduct
Console.WriteLine($"Тип змінної: Product, тип об'єкта: {item.GetType().Name}");
Sell(customer, item, 2);
Sell(customer, catalog[3], 3);   // FoodProduct — ціна зі знижкою
Sell(customer, catalog[4], 10);  // недостатньо на складі

// 4. Перевірка некоректних даних у похідних класах
Console.WriteLine("\n=== Перевірка некоректних даних ===");
Try("Гарантія 18 місяців", () => new ElectronicsProduct("Навушники", 999, "Sony", 18));
Try("Прострочений продукт", () => new FoodProduct("Молоко", 42, today.AddDays(-1)));
Try("Знижка 90 %", () => new ClothingProduct("Светр", 1200, "S", 90));
Try("Розмір «XXXL»", () => new ClothingProduct("Джинси", 1500, "XXXL"));

static void PrintCatalog(IEnumerable<Product> products)
{
    foreach (Product product in products)
        Console.WriteLine(product.GetInfo());   // викликається перевизначена версія
}

static void Sell(Customer customer, Product product, int amount)
{
    try
    {
        product.RemoveProduct(amount);
        decimal cost = product.CalculatePrice() * amount;
        Console.WriteLine($"{customer.Name} купує «{product.Name}» × {amount}: " +
                          $"{cost:F2} грн (залишок {product.Quantity} шт.)");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"[ПОМИЛКА] {ex.Message}");
    }
}

static void Try(string action, Func<object> create)
{
    try
    {
        create();
        Console.WriteLine($"[OK]      {action}");
    }
    catch (ArgumentException ex)
    {
        // Прибираємо службовий хвіст " (Parameter '...')" з повідомлення
        int cut = ex.Message.IndexOf(" (", StringComparison.Ordinal);
        string message = cut >= 0 ? ex.Message[..cut] : ex.Message;
        Console.WriteLine($"[ПОМИЛКА] {action}: {message}");
    }
}
