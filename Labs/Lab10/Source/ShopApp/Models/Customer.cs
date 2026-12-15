namespace ShopApp.Models;

/// <summary>Покупець інтернет-магазину.</summary>
public class Customer
{
    private string _name = string.Empty;
    private string? _email;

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

    /// <summary>Необов'язковий email (null — не вказано).</summary>
    public string? Email
    {
        get => _email;
        set => _email = value switch
        {
            null => null,
            _ when string.IsNullOrWhiteSpace(value) => null,
            { } text when text.Contains('@') => text.Trim(),
            _ => throw new ArgumentException("Некоректний email.", nameof(Email))
        };
    }

    /// <summary>Необов'язковий телефон (null — не вказано).</summary>
    public string? Phone { get; set; }

    public override string ToString() => Name;
}
