using System.Text;
using ShopApp.Common;
using ShopApp.Models;
using ShopApp.Services;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

// 1. Узагальнений контейнер: каталог магазину Dictionary<int, Product>
ProductContainer<Product> catalog = new();
catalog.Add(new ElectronicsProduct("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Lenovo", 12, 5));
catalog.Add(new ElectronicsProduct("Смартфон Samsung Galaxy A55", 15999m, "Samsung", 36, 8));
catalog.Add(new ElectronicsProduct("Навушники Sony WH-1000XM5", 13499.00m, "Sony", 24, 0));
catalog.Add(new FoodProduct("Сир твердий «Звенигора», 1 кг", 389m, today.AddDays(30), 20));
catalog.Add(new FoodProduct("Йогурт полуничний, 0,5 л", 54.90m, today.AddDays(2), 40));
catalog.Add(new ClothingProduct("Куртка зимова", 2899.00m, "M", 25, 6));
catalog.Add(new ClothingProduct("Футболка базова", 399.00m, "L", quantity: 15));

Console.WriteLine($"=== Каталог ({catalog.Count} товарів) ===");
foreach ((int id, Product product) in catalog.Items)
    Console.WriteLine($"#{id} {product.Name} — {product.CalculatePrice():F2} грн, " +
                      $"{product.Quantity} шт.");

// Доступ за ключем
Console.WriteLine("\n=== Доступ за ID ===");
Console.WriteLine($"catalog[2] → {catalog[2].Name}");
Console.WriteLine($"TryGet(99) → {(catalog.TryGet(99, out _) ? "знайдено" : "немає")}");

// 2. Ітератори з yield return
Console.WriteLine("\n=== Категорія «Електроніка» (yield return) ===");
foreach (Product product in catalog.GetByCategory("Електроніка"))
    Console.WriteLine(product.IsInStock
        ? $"- {product.Name}"
        : $"- {product.Name} (немає в наявності)");

Console.WriteLine("\n=== Категорія «Одяг» ===");
foreach (Product product in catalog.GetByCategory("одяг"))
    Console.WriteLine($"- {product.Name}, {product.CalculatePrice():F2} грн");

Console.WriteLine("\n=== Продукти зі знижкою (GetOfType + Find) ===");
IEnumerable<FoodProduct> discounted =
    ProductContainer<Product>.Find(catalog.GetOfType<FoodProduct>(), f => f.IsExpiringSoon);
foreach (FoodProduct food in discounted)
    Console.WriteLine($"- {food.Name}: {food.Price:F2} → {food.CalculatePrice():F2} грн");

// Типобезпечний контейнер лише для електроніки
ProductContainer<ElectronicsProduct> warrantyStock = new();
foreach (ElectronicsProduct item in catalog.GetOfType<ElectronicsProduct>())
    warrantyStock.Add(item);
// warrantyStock.Add(catalog[4]);   // помилка компіляції: Product не є ElectronicsProduct
IEnumerable<ElectronicsProduct> longWarranty = ProductContainer<ElectronicsProduct>
    .Find(warrantyStock.Items.Values, e => e.WarrantyMonths >= 24);
Console.WriteLine($"\nЕлектроніка з гарантією ≥ 24 міс. ({warrantyStock.Count} у контейнері):");
foreach (ElectronicsProduct e in longWarranty)
    Console.WriteLine($"- {e.Name}: {e.WarrantyMonths} міс.");

// 3. Кошик: List<Product> + Stack<Product> для скасування
Console.WriteLine("\n=== Кошик ===");
ShoppingCart cart = new(new Customer("Андрій Шевченко"));
cart.Add(catalog[2]);          // смартфон
cart.Add(catalog[5], 3);       // йогурт × 3
cart.Add(catalog[6]);          // куртка
cart.Add(catalog[7], 2);       // футболка × 2
PrintCart(cart);

Product? undone = cart.UndoLast();
Console.WriteLine($"\nUndoLast() → прибрано «{undone?.Name}»");
undone = cart.UndoLast();
Console.WriteLine($"UndoLast() → прибрано «{undone?.Name}»");
PrintCart(cart);

Console.WriteLine();
Try("Додати 10 курток (на складі 6)", () => cart.Add(catalog[6], 10));
Try("Додати навушники (немає в наявності)", () => cart.Add(catalog[3]));

Console.WriteLine();
OperationResult<decimal> order = cart.Checkout();
Console.WriteLine(order);
Console.WriteLine(cart.Checkout());   // повторне оформлення порожнього кошика

Console.WriteLine("\n=== Залишки після замовлення ===");
foreach (int id in new[] { 2, 5, 6 })
    Console.WriteLine($"#{id} {catalog[id].Name}: {catalog[id].Quantity} шт.");

// Видалення з каталогу
Console.WriteLine($"\nRemove(3) → {catalog.Remove(3)}, Remove(3) → {catalog.Remove(3)}, " +
                  $"у каталозі {catalog.Count} товарів");

static void PrintCart(ShoppingCart cart)
{
    Console.WriteLine($"Покупець: {cart.Customer.Name}, одиниць у кошику: {cart.Count}");
    foreach (var (product, quantity, sum) in cart.GetLines())
        Console.WriteLine($"  {product.Name} × {quantity} = {sum:F2} грн");
    Console.WriteLine($"  Разом: {cart.Total:F2} грн");
}

static void Try(string action, Action operation)
{
    try
    {
        operation();
        Console.WriteLine($"[OK]      {action}");
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($"[ПОМИЛКА] {action}: {ex.Message}");
    }
}
