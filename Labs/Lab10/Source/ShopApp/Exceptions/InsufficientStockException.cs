namespace ShopApp.Exceptions;

/// <summary>
/// Спроба придбати або списати більше одиниць товару, ніж є на складі.
/// Успадковується від InvalidOperationException: операція неможлива
/// за поточного стану об'єкта, а не через неправильний формат аргументу.
/// </summary>
public sealed class InsufficientStockException : InvalidOperationException
{
    public InsufficientStockException(string productName, int requested, int available)
        : base($"Недостатньо товару «{productName}»: на складі {available} шт., " +
               $"потрібно {requested} шт.")
    {
        ProductName = productName;
        Requested = requested;
        Available = available;
    }

    public string ProductName { get; }

    public int Requested { get; }

    public int Available { get; }

    public int Shortage => Requested - Available;
}
