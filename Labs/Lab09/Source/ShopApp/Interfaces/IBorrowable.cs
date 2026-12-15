using ShopApp.Models;

namespace ShopApp.Interfaces;

/// <summary>
/// Контракт для об'єктів, які можна видати покупцю (у прокат / на тест)
/// і згодом повернути.
/// </summary>
public interface IBorrowable
{
    string Name { get; }

    bool IsBorrowed { get; }

    /// <summary>Покупець, у якого зараз перебуває об'єкт (або null).</summary>
    Customer? Borrower { get; }

    /// <summary>Вартість видачі на вказану кількість днів.</summary>
    decimal CalculateRentalPrice(int days);

    void Borrow(Customer customer);

    void Return();
}
