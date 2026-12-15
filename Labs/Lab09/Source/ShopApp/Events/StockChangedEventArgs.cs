using ShopApp.Models;

namespace ShopApp.Events;

/// <summary>Аргументи події зміни залишку: товар, попередня та нова кількість.</summary>
public sealed class StockChangedEventArgs : EventArgs
{
    public StockChangedEventArgs(Product product, int oldQuantity, int newQuantity)
    {
        Product = product;
        OldQuantity = oldQuantity;
        NewQuantity = newQuantity;
    }

    public Product Product { get; }

    public int OldQuantity { get; }

    public int NewQuantity { get; }

    public int Delta => NewQuantity - OldQuantity;
}
