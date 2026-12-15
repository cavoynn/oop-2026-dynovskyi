using System.Text;
using ShopApp.Common;
using ShopApp.Exceptions;
using ShopApp.Models;
using ShopApp.Services;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

ProductContainer<Product> catalog = new();
Product[] initial =
[
    new ElectronicsProduct("Смартфон Samsung Galaxy A55", 15999m, "Samsung", 36, 8),
    new ElectronicsProduct("Павербанк Xiaomi 20000 mAh", 1199m, "Xiaomi", 12, 25),
    new FoodProduct("Кава в зернах Lavazza, 1 кг", 899m, today.AddDays(180), 4),
    new ClothingProduct("Куртка зимова", 2899m, "M", 25, 6),
    new ClothingProduct("Футболка базова", 399m, "L", quantity: 15),
];
foreach (Product product in initial)
    catalog.Add(product);

Product phone = catalog[1], powerbank = catalog[2], coffee = catalog[3],
        jacket = catalog[4], tshirt = catalog[5];
Customer andrii = new("Андрій Шевченко");
Customer maria = new("Марія Бондаренко");
OrderService service = new();

PrintStock("Початкові залишки");

// 1. Перевірка вхідних даних: стандартні винятки з точним параметром
Console.WriteLine("\n=== 1. Перевірка вхідних даних ===");
Check("Від'ємна ціна", () => phone.Price = -1);
Check("Списати 0 одиниць", () => phone.RemoveProduct(0));
Check("Товар без назви", () => new FoodProduct(" ", 10, today.AddDays(5)));
Check("Рядок замовлення з кількістю -2", () => new OrderLine(tshirt, -2));
Check("Рядок замовлення без товару", () => new OrderLine(null!, 1));
Check("Замовлення без покупця", () => new Order(null!, [new OrderLine(tshirt, 1)]));
Check("Порожнє замовлення", () => new Order(andrii, []));

// 2. Власний виняток InsufficientStockException
Console.WriteLine("\n=== 2. InsufficientStockException ===");
try
{
    coffee.RemoveProduct(10);
}
catch (InsufficientStockException ex)
{
    Console.WriteLine($"Перехоплено: {ex.Message}");
    Console.WriteLine($"  Requested = {ex.Requested}, Available = {ex.Available}, " +
                      $"Shortage = {ex.Shortage}");
}
Console.WriteLine($"Залишок кави після відмови: {coffee.Quantity} шт. (не змінився)");

// 3. Межа оброблення помилок у сервісі оформлення
Console.WriteLine("\n=== 3. Сервіс оформлення замовлення ===");
Place("Коректне замовлення", andrii, [(phone, 1), (tshirt, 3)]);
Place("Граничне: уся кава (4 з 4)", maria, [(coffee, 4)]);
Place("Кава вже закінчилась", maria, [(coffee, 1)]);
Place("Павербанк 2 + куртка 4 + куртка 3 (є 6)", andrii,
      [(powerbank, 2), (jacket, 4), (jacket, 3)]);
Place("Кількість 0", andrii, [(tshirt, 0)]);
Place("Без покупця", null!, [(tshirt, 1)]);
Place("Порожній список", maria, []);
PrintStock("Залишки після очікуваних помилок");

// Неочікувана помилка під час списання: збій у підписнику події
Console.WriteLine("\n=== Неочікувана помилка та відкат ===");
bool warehouseDown = true;
jacket.StockChanged += (_, e) =>
{
    if (warehouseDown && e.Delta < 0)
        throw new IOException("Склад не відповідає: списання куртки не збережено");
};
try
{
    service.TryPlaceOrder(maria, [(powerbank, 5), (jacket, 2)]);
}
catch (Exception ex)   // межа рівня програми: лише фіксуємо й продовжуємо роботу
{
    Console.WriteLine($"[НЕОЧІКУВАНА ПОМИЛКА] {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"IsProcessing після збою: {service.IsProcessing}");
PrintStock("Залишки після відкату");

warehouseDown = false;
Place("Повтор після відновлення складу", maria, [(powerbank, 5), (jacket, 2)]);

Console.WriteLine($"\nОформлено замовлень: {service.Orders.Count} " +
                  $"(номери: {string.Join(", ", service.Orders.Select(o => o.Number))})");
PrintStock("Підсумкові залишки");

void Place(string title, Customer customer, List<(Product, int)> items)
{
    OperationResult<Order> result = service.TryPlaceOrder(customer, items);
    Console.WriteLine($"{title}:\n  {result}");
}

void PrintStock(string title)
{
    Console.WriteLine($"\n--- {title} ---");
    foreach (Product p in catalog.Items.Values)
        Console.WriteLine($"  {p.Name,-30} {p.Quantity,3} шт.");
}

static void Check(string action, Action operation)
{
    try
    {
        operation();
        Console.WriteLine($"[OK]      {action}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"[ВІДХИЛЕНО] {action}: {ex.GetType().Name}, " +
                          $"параметр «{ex.ParamName}»");
    }
}
