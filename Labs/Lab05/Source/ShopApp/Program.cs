using System.Text;
using ShopApp.Common;
using ShopApp.Models;
using static ShopApp.Services.ProductTools;

Console.OutputEncoding = Encoding.UTF8;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

ElectronicsProduct laptop = new("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Lenovo", 12, 5);
ElectronicsProduct phone = new("Смартфон Samsung Galaxy A55", 15999.00m, "Samsung", 36, 8);
FoodProduct cheese = new("Сир твердий «Звенигора», 1 кг", 389.00m, today.AddDays(30), 20);
ClothingProduct jacket = new("Куртка зимова", 2899.00m, "M",
                             discountPercent: 25, quantity: 1);
Customer andrii = new("Андрій Шевченко");

// 1. Узагальнений метод з обмеженням where T : Product
Console.WriteLine("=== DescribeProduct<T> ===");
Console.WriteLine(DescribeProduct(laptop));    // T = ElectronicsProduct
Console.WriteLine(DescribeProduct(cheese));    // T = FoodProduct
Console.WriteLine(DescribeProduct(jacket));    // T = ClothingProduct
Console.WriteLine(DescribeProduct<Product>(phone));   // T задано явно
// DescribeProduct(andrii);   // помилка компіляції: Customer не є Product

// 2. ChooseBy<T, TKey> — аргументи типу виводяться компілятором
Console.WriteLine("\n=== ChooseBy<T, TKey> ===");
ElectronicsProduct longerWarranty = ChooseBy(laptop, phone, p => p.WarrantyMonths);
Console.WriteLine($"Довша гарантія: {longerWarranty.Name} " +
                  $"— {longerWarranty.WarrantyMonths} міс.");

ElectronicsProduct pricier = ChooseBy(laptop, phone, p => p.CalculatePrice());
Console.WriteLine($"Дорожчий: {pricier.Name} — {pricier.CalculatePrice():F2} грн");

// Товари різних типів: T вказано явно як спільний базовий тип Product
Product pricierOfTwo = ChooseBy<Product, decimal>(cheese, jacket, p => p.CalculatePrice());
Console.WriteLine($"Дорожчий з сиру та куртки: {pricierOfTwo.Name}");

string longerName = ChooseBy(laptop.Name, jacket.Name, s => s.Length);   // T = string
Console.WriteLine($"Довша назва: {longerName}");

// 3. OperationResult<T> — результат операції зберігає точний тип товару
Console.WriteLine("\n=== OperationResult<T> ===");
OperationResult<FoodProduct> sold = Sell(cheese, 3);
Console.WriteLine(sold);
if (sold.IsSuccess && sold.Value is FoodProduct food)
    Console.WriteLine($"  Value: {food.Name}, придатний ще {food.DaysLeft} дн.");

OperationResult<ElectronicsProduct> tooMany = Sell(laptop, 50);
Console.WriteLine(tooMany);
Console.WriteLine($"  Value is null: {tooMany.Value is null}");

OperationResult<ClothingProduct> lent = Lend(jacket, andrii);
Console.WriteLine(lent);
Console.WriteLine($"  Розмір виданої куртки: {lent.Value?.Size}");   // без приведення типу

Console.WriteLine(Lend(jacket, andrii));    // повторна видача — помилка
// Lend(cheese, andrii);   // помилка компіляції: FoodProduct не реалізує IBorrowable

OperationResult<int> parsed = ParseQuantity("12");
Console.WriteLine($"{parsed} → {parsed.Value}");
Console.WriteLine(ParseQuantity("дванадцять"));

static OperationResult<int> ParseQuantity(string text) =>
    int.TryParse(text, out int value) && value >= 0
        ? OperationResult<int>.Success(value, $"Кількість «{text}» розпізнано")
        : OperationResult<int>.Failure($"«{text}» не є коректною кількістю");
