namespace ShopApp.Models;

/// <summary>
/// Відомості про поточну видачу: хто взяв і коли.
/// Використовується товарами через композицію.
/// </summary>
public class RentalRecord
{
    public RentalRecord(Customer customer, DateTime borrowedAt)
    {
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        BorrowedAt = borrowedAt;
    }

    public Customer Customer { get; }

    public DateTime BorrowedAt { get; }
}
