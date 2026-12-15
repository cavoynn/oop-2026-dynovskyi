using System.Text;
using ShopApp.Models;

Console.OutputEncoding = Encoding.UTF8;

Product product1 = new()
{
    Name = "Ноутбук Lenovo IdeaPad 5",
    Price = 32999.99m,
    Category = "Електроніка"
};

Product product2 = new()
{
    Name = "Кавоварка Philips",
    Price = 4599.00m,
    Category = "Побутова техніка"
};

Customer customer1 = new()
{
    Name = "Андрій Шевченко"
};

Customer customer2 = new()
{
    Name = "Марія Бондаренко"
};

Console.WriteLine("Товари:");
Console.WriteLine($"{product1.Name} – {product1.Price:F2} грн, категорія: {product1.Category}");
Console.WriteLine($"{product2.Name} – {product2.Price:F2} грн, категорія: {product2.Category}");

Console.WriteLine("\nПокупці:");
Console.WriteLine(customer1.Name);
Console.WriteLine(customer2.Name);
