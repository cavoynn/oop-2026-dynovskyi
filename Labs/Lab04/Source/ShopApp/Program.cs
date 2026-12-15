using System.Text;
using ShopApp.Interfaces;
using ShopApp.Models;
using ShopApp.Services;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

// Каталог товарів з ЛР № 3: ієрархія класів і поліморфізм зберігаються
List<Product> catalog =
[
    new ElectronicsProduct("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Lenovo", 12, 5),
    new ElectronicsProduct("Смартфон Samsung Galaxy A55", 15999.00m, "Samsung", 36, 8),
    new FoodProduct("Сир твердий «Звенигора», 1 кг", 389.00m, today.AddDays(30), 20),
    new ClothingProduct("Костюм класичний", 5200.00m, "L", quantity: 3),
    new ClothingProduct("Куртка зимова", 2899.00m, "M", discountPercent: 25, quantity: 1),
];

Customer andrii = new("Андрій Шевченко");
Customer maria = new("Марія Бондаренко");

Console.WriteLine("=== Каталог товарів ===");
foreach (Product product in catalog)
    Console.WriteLine(product.GetInfo());

// 1. Композиція: бібліотека містить об'єкти, які можна видати
Library library = new("Прокат магазину ShopApp");
foreach (IBorrowable item in catalog.OfType<IBorrowable>())   // FoodProduct не потрапить
    library.Add(item);

Console.WriteLine($"\n=== {library.Name}: {library.Count} об'єкти ===");
PrintLibrary(library);

// 2. Пошук
Console.WriteLine("\n=== Пошук ===");
IBorrowable? found = library.Find("смартфон samsung galaxy a55");
Console.WriteLine($"Find(\"смартфон samsung galaxy a55\") → {found?.Name}");
List<IBorrowable> results = library.Search("к");
Console.WriteLine($"Search(\"к\") → {string.Join("; ", results.Select(i => i.Name))}");
Console.WriteLine($"Find(\"Планшет\") → {library.Find("Планшет")?.Name ?? "не знайдено"}");

// 3. Поліморфна робота через інтерфейс: одна колекція, різні класи
Console.WriteLine("\n=== Видача (List<IBorrowable>) ===");
List<IBorrowable> order = [library.Items[1], library.Items[2], library.Items[3]];
foreach (IBorrowable item in order)
    Run($"Видати «{item.Name}» на 3 дн.", () =>
    {
        item.Borrow(andrii);
        return $"вартість {item.CalculateRentalPrice(3):F2} грн, " +
               $"покупець {item.Borrower!.Name} ({item.GetType().Name})";
    });

Console.WriteLine("\n=== Помилкові операції ===");
Run("Видати ту саму куртку ще раз", () => { library.Items[3].Borrow(maria); return ""; });
Run("Повернути ноутбук, який не видавали", () => { library.Items[0].Return(); return ""; });
Run("Видалити видану куртку", () => $"{library.Remove("Куртка зимова")}");
Run("Додати ноутбук удруге", () => { library.Add(library.Items[0]); return ""; });

Console.WriteLine("\n=== Стан бібліотеки ===");
PrintLibrary(library);

Console.WriteLine("\n=== Повернення ===");
foreach (IBorrowable item in library.GetBorrowed().ToList())
    Run($"Повернути «{item.Name}»", () => { item.Return(); return "на складі знову"; });

Console.WriteLine("\n=== Видалення ===");
Run("Видалити «Костюм класичний»", () => $"видалено: {library.Remove("Костюм класичний")}");
Console.WriteLine($"У бібліотеці лишилось об'єктів: {library.Count}");

Console.WriteLine("\n=== Каталог після операцій ===");
foreach (Product product in catalog)
    Console.WriteLine($"{product.Name}: на складі {product.Quantity} шт.");

static void PrintLibrary(Library library)
{
    foreach (IBorrowable item in library.Items)
    {
        string state = item.IsBorrowed ? $"видано: {item.Borrower!.Name}" : "доступний";
        Console.WriteLine($"- {item.Name} — {state}, " +
                          $"доба: {item.CalculateRentalPrice(1):F2} грн");
    }
}

static void Run(string action, Func<string> operation)
{
    try
    {
        string result = operation();
        Console.WriteLine($"[OK]      {action}" + (result.Length > 0 ? $": {result}" : ""));
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        int cut = ex.Message.IndexOf(" (", StringComparison.Ordinal);
        string message = cut >= 0 ? ex.Message[..cut] : ex.Message;
        Console.WriteLine($"[ПОМИЛКА] {action}: {message}");
    }
}
