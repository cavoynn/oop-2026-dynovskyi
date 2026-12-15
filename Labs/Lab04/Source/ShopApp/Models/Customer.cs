namespace ShopApp.Models;

/// <summary>Покупець інтернет-магазину.</summary>
public class Customer
{
    private string _name = string.Empty;

    public Customer(string name)
    {
        Name = name;
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Ім'я покупця не може бути порожнім.", nameof(Name));
            _name = value.Trim();
        }
    }

    public override string ToString() => Name;
}
