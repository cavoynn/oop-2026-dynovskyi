using System.Text;
using ShopApp.Models;
using ShopApp.Services;
using static ShopApp.Services.CatalogQueries;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

ProductContainer<Product> catalog = new();
Product[] initial =
[
    new ElectronicsProduct("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Lenovo", 12, 5),
    new ElectronicsProduct("Смартфон Samsung Galaxy A55", 15999m, "Samsung", 36, 8),
    new ElectronicsProduct("Навушники Sony WH-1000XM5", 13499m, "Sony", 24, 0),
    new ElectronicsProduct("Павербанк Xiaomi 20000 mAh", 1199m, "Xiaomi", 12, 25),
    new FoodProduct("Сир твердий «Звенигора», 1 кг", 389m, today.AddDays(30), 20),
    new FoodProduct("Йогурт полуничний, 0,5 л", 54.90m, today.AddDays(2), 40),
    new FoodProduct("Кава в зернах Lavazza, 1 кг", 899m, today.AddDays(180), 12),
    new ClothingProduct("Куртка зимова", 2899m, "M", 25, 6),
    new ClothingProduct("Футболка базова", 399m, "L", quantity: 15),
    new ClothingProduct("Джинси класичні", 1499m, "M", 10, 9),
];
foreach (Product product in initial)
    catalog.Add(product);

IEnumerable<Product> products = catalog.Items.Values;   // «живе» джерело даних

// 1. Фільтрація та сортування
Console.WriteLine("=== 1. Товари від 300 до 3000 грн, за ціною ===");
foreach (Product p in FilterByPrice(products, 300, 3000))
    Console.WriteLine($"{p.CalculatePrice(),10:F2} грн  {p.Name} [{p.Category}]");

Console.WriteLine("\n=== Одяг до 2000 грн ===");
foreach (Product p in FilterByPrice(products, 0, 2000, "Одяг"))
    Console.WriteLine($"{p.CalculatePrice(),10:F2} грн  {p.Name}");

// 2. Проєкція
Console.WriteLine("\n=== 2. Проєкція каталогу (ProductView) ===");
foreach (ProductView view in ToViews(products).OrderBy(v => v.Category).ThenBy(v => v.Name))
    Console.WriteLine($"{view.Name,-32} {view.Price,10:F2} грн  {view.Category}");

Console.WriteLine("\n=== Проєкція в анонімний тип ===");
var stockValue = products
    .Where(p => p.IsInStock)
    .Select(p => new { p.Name, Value = p.CalculateStockValue() })
    .OrderByDescending(x => x.Value)
    .Take(3);
foreach (var item in stockValue)
    Console.WriteLine($"{item.Name,-32} залишок на {item.Value,12:F2} грн");

Console.WriteLine("\n=== Запитний синтаксис: у наявності до 1000 грн ===");
foreach (ProductView view in CheapInStock(products, 1000))
    Console.WriteLine($"[{view.Category}] {view.Name} — {view.Price:F2} грн");

// 3. Групування та агрегування
Console.WriteLine("\n=== 3. Статистика за категоріями (GroupBy) ===");
Console.WriteLine($"{"Категорія",-20} {"К-сть",5} {"Сер. ціна",11} {"Мін.",10} " +
                  $"{"Макс.",10} {"Склад",6}");
foreach (CategoryStats s in GetCategoryStats(products))
    Console.WriteLine($"{s.Category,-20} {s.Count,5} {s.AveragePrice,11:F2} " +
                      $"{s.MinPrice,10:F2} {s.MaxPrice,10:F2} {s.TotalStock,6}");

Console.WriteLine("\n=== Структура груп ===");
foreach (IGrouping<string, Product> group in products.GroupBy(p => p.Category))
{
    Console.WriteLine($"{group.Key} ({group.Count()}):");
    foreach (Product p in group.OrderBy(p => p.Name))
        Console.WriteLine($"    {p.Name}");
}

Console.WriteLine("\n=== Агрегати по всьому каталогу ===");
Console.WriteLine($"Count: {products.Count()}, " +
                  $"у наявності: {products.Count(p => p.IsInStock)}");
decimal stockTotal = products.Sum(p => p.CalculateStockValue());
Console.WriteLine($"Sum (вартість складу): {stockTotal:F2} грн");
Console.WriteLine($"Average ціна: {products.Average(p => p.CalculatePrice()):F2} грн");
Console.WriteLine($"Min / Max: {products.Min(p => p.CalculatePrice()):F2} / " +
                  $"{products.Max(p => p.CalculatePrice()):F2} грн");
Product priciest = products.Aggregate(
    (a, b) => a.CalculatePrice() >= b.CalculatePrice() ? a : b);
Console.WriteLine($"Aggregate (найдорожчий): {priciest.Name}");
string brands = products.OfType<ElectronicsProduct>()
                        .Select(e => e.Brand)
                        .Aggregate((acc, b) => $"{acc}, {b}");
Console.WriteLine($"Aggregate (бренди): {brands}");

// SelectMany: усі товари з кількох кошиків
ShoppingCart cart1 = new(new Customer("Андрій Шевченко"));
cart1.Add(catalog[2]);
cart1.Add(catalog[6], 3);
ShoppingCart cart2 = new(new Customer("Марія Бондаренко"));
cart2.Add(catalog[6], 2);
cart2.Add(catalog[9]);
cart2.Add(catalog[2]);
List<ShoppingCart> carts = [cart1, cart2];

Console.WriteLine("\n=== SelectMany: популярність товарів у кошиках ===");
var popular = carts
    .SelectMany(c => c.Items)
    .GroupBy(p => p.Name)
    .Select(g => new { Name = g.Key, Units = g.Count() })
    .OrderByDescending(x => x.Units);
foreach (var x in popular)
    Console.WriteLine($"{x.Name}: {x.Units} шт.");

// 4. Відкладене та негайне виконання
Console.WriteLine("\n=== 4. Відкладене vs негайне виконання ===");
int checks = 0;
IEnumerable<Product> cheapQuery = products.Where(p =>
{
    checks++;
    return p.CalculatePrice() < 500;
});
Console.WriteLine($"Запит створено, перевірок виконано: {checks}");

List<Product> snapshot = cheapQuery.ToList();          // негайне виконання
Console.WriteLine($"Після ToList(): перевірок {checks}, у знімку {snapshot.Count} товари");

catalog.Add(new FoodProduct("Хліб житній", 32.50m, today.AddDays(3), 30));
catalog.Add(new ClothingProduct("Шкарпетки, 3 пари", 199m, "M", quantity: 50));
Console.WriteLine("До каталогу додано 2 дешеві товари");

checks = 0;
Console.WriteLine($"Запит (відкладено): {cheapQuery.Count()} товарів, перевірок {checks}");
Console.WriteLine($"Знімок ToList():    {snapshot.Count} товари — не змінився");
Console.WriteLine("Нові дешеві товари у запиті: " +
                  string.Join(", ", cheapQuery.Except(snapshot).Select(p => p.Name)));
