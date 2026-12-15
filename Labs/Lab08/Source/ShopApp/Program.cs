using System.Text;
using ShopApp.Models;
using ShopApp.Services;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

ProductContainer<Product> catalog = new();
Product[] initial =
[
    new ElectronicsProduct("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Lenovo", 12, 5),
    new ElectronicsProduct("Смартфон Samsung Galaxy A55", 15999m, "Samsung", 36, 8),
    new ElectronicsProduct("Павербанк Xiaomi 20000 mAh", 1199m, "Xiaomi", 12, 25),
    new FoodProduct("Сир твердий «Звенигора», 1 кг", 389m, today.AddDays(30), 20),
    new FoodProduct("Кава в зернах Lavazza, 1 кг", 899m, today.AddDays(180), 4),
    new ClothingProduct("Куртка зимова", 2899m, "M", 25, 6),
    new ClothingProduct("Футболка базова", 399m, "L", quantity: 15),
];
foreach (Product product in initial)
    catalog.Add(product);
IEnumerable<Product> products = catalog.Items.Values;

// 1. Власний делегат ProductFilter
Console.WriteLine("=== 1. Делегат ProductFilter ===");
PrintFiltered("Ціна до 1000 грн", ProductFilters.MaxPrice(1000));
PrintFiltered("Категорія «Електроніка»", ProductFilters.InCategory("Електроніка"));
PrintFiltered("Залишок менше 6 шт.", ProductFilters.LowStock(6));
PrintFiltered("Одяг до 1000 грн (And)",
    ProductFilters.InCategory("Одяг").And(ProductFilters.MaxPrice(1000)));

int minUnits = 10;
ProductFilter plenty = p => p.Quantity >= minUnits;   // лямбда із замиканням
PrintFiltered($"Залишок ≥ {minUnits} шт.", plenty);
minUnits = 20;                                        // змінна захоплена, не скопійована
PrintFiltered($"Залишок ≥ {minUnits} шт. (та сама лямбда)", plenty);

// 2–3. Подія StockChanged і підписник StockMonitor
Console.WriteLine("\n=== 2. Подія StockChanged + підписник StockMonitor ===");
List<string> journal = new();
Action<string> notify = message => Console.WriteLine($"  >> {message}");
notify += journal.Add;                                // багатоадресний делегат

using StockMonitor monitor = new(threshold: 5, notify);
foreach (Product product in products)
    monitor.Watch(product);
Console.WriteLine($"Монітор стежить за {monitor.WatchedCount} товарами, поріг 5 шт.");

// Ще один підписник — лямбда, що просто логує всі зміни
int eventsCount = 0;
catalog[1].StockChanged += (_, e) =>
{
    eventsCount++;
    Console.WriteLine($"  [лог] {e.Product.Name}: {e.OldQuantity} → {e.NewQuantity} " +
                      $"({e.Delta:+#;-#})");
};

Console.WriteLine("\nПродаж 2 ноутбуків:");
catalog[1].RemoveProduct(2);
Console.WriteLine("Продаж ще 1 ноутбука:");
catalog[1].RemoveProduct(1);

// Замовлення через кошик: Checkout списує товари → спрацьовують події
Console.WriteLine("\nОформлення кошика Марії:");
Customer maria = new("Марія Бондаренко");
ShoppingCart cart = new(maria);
cart.Add(catalog[5], 4);   // кава × 4 (залишок 4)
cart.Add(catalog[6], 2);   // куртка × 2
cart.Add(catalog[3]);      // павербанк
Order order = new(maria, cart.GetLines().Select(l => new OrderLine(l.Product, l.Quantity)));
Console.WriteLine(cart.Checkout());

Console.WriteLine("\nПоповнення кави на 10 шт.:");
catalog[5].AddProduct(10);

// Func<Order, decimal> — різні правила розрахунку суми замовлення
Console.WriteLine($"\n=== 3. Сума замовлення №{order.Number} ({order.TotalUnits} од.) ===");
Func<Order, decimal> plain = o => o.Lines.Sum(l => l.Product.CalculatePrice() * l.Quantity);
Func<Order, decimal> withDelivery = o => plain(o) + (plain(o) >= 5000 ? 0 : 150);
Func<Order, decimal> promo = o => Math.Round(plain(o) * 0.95m, 2);
Console.WriteLine($"Звичайна сума:            {order.CalculateTotal(plain),10:F2} грн");
Console.WriteLine($"З доставкою (150 грн,");
Console.WriteLine($"  від 5000 — безкоштовно): {order.CalculateTotal(withDelivery),10:F2} грн");
Console.WriteLine($"З промокодом −5 %:        {order.CalculateTotal(promo),10:F2} грн");

// Відписка
Console.WriteLine("\n=== Відписка ===");
monitor.Unwatch(catalog[2]);
Console.WriteLine($"Монітор більше не стежить за смартфоном; " +
                  $"товарів під наглядом: {monitor.WatchedCount}");
catalog[2].RemoveProduct(6);    // 8 → 2, але сповіщення не буде
Console.WriteLine($"Смартфон: залишок {catalog[2].Quantity} шт., сповіщень не надійшло");

Console.WriteLine($"\nЖурнал сповіщень ({journal.Count}):");
journal.ForEach(line => Console.WriteLine($"  {line}"));
Console.WriteLine($"Подій від ноутбука, отриманих лямбда-підписником: {eventsCount}");

void PrintFiltered(string title, ProductFilter filter)
{
    List<Product> found = ProductFilters.Apply(products, filter);
    Console.WriteLine($"{title}: " + string.Join("; ", found.Select(p => p.Name)));
}
