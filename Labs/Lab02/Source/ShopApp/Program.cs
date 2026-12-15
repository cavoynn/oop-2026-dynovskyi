using System.Text;
using ShopApp.Models;

Console.OutputEncoding = Encoding.UTF8;

// 1. Створення об'єктів через конструктори
Product laptop = new("Ноутбук Lenovo IdeaPad 5", 32999.99m, "Електроніка", 5);
Product coffeeMaker = new("Кавоварка Philips", 4599.00m, "Побутова техніка");

Customer customer1 = new("Андрій Шевченко");
Customer customer2 = new("Марія Бондаренко");

Console.WriteLine("=== Товари ===");
Console.WriteLine(laptop);
Console.WriteLine(coffeeMaker);

Console.WriteLine("\n=== Покупці ===");
Console.WriteLine(customer1);
Console.WriteLine(customer2);

// 2. Зміна властивостей з коректними значеннями
Console.WriteLine("\n=== Зміна ціни ===");
laptop.Price = 31499.00m;
Console.WriteLine($"Нова ціна ноутбука: {laptop.Price:F2} грн");

// 3. Керування станом товару
Console.WriteLine("\n=== Керування залишками ===");
coffeeMaker.AddProduct(10);
Console.WriteLine($"Надійшло 10 шт. → {coffeeMaker.Name}: {coffeeMaker.Quantity} шт.");

coffeeMaker.RemoveProduct(3);
Console.WriteLine($"Продано 3 шт.   → {coffeeMaker.Name}: {coffeeMaker.Quantity} шт.");

// coffeeMaker.Quantity = 100;   // помилка компіляції: set є private

// 4. Обробка некоректних даних
Console.WriteLine("\n=== Перевірка некоректних даних ===");
Try("Списати 20 кавоварок (є лише 7)", () => coffeeMaker.RemoveProduct(20));
Try("Встановити від'ємну ціну", () => laptop.Price = -100);
Try("Встановити порожню категорію", () => laptop.Category = "   ");
Try("Створити товар без назви", () => new Product("", 100, "Різне"));
Try("Створити покупця з порожнім ім'ям", () => new Customer(""));
Try("Додати 0 одиниць товару", () => laptop.AddProduct(0));

Console.WriteLine("\n=== Стан після всіх операцій ===");
Console.WriteLine(laptop);
Console.WriteLine(coffeeMaker);

static void Try(string action, Action operation)
{
    try
    {
        operation();
        Console.WriteLine($"[OK]      {action}");
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        // Прибираємо службовий хвіст " (Parameter '...')" з повідомлення
        int cut = ex.Message.IndexOf(" (", StringComparison.Ordinal);
        string message = cut >= 0 ? ex.Message[..cut] : ex.Message;
        Console.WriteLine($"[ПОМИЛКА] {action}: {message}");
    }
}
