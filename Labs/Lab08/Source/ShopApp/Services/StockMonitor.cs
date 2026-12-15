using ShopApp.Events;
using ShopApp.Models;

namespace ShopApp.Services;

/// <summary>
/// Підписник на подію StockChanged. Формує сповіщення, коли залишок
/// товару опускається нижче порогу або товар закінчується.
/// Сповіщення передаються через делегат Action&lt;string&gt;.
/// </summary>
public sealed class StockMonitor : IDisposable
{
    private readonly List<Product> _watched = new();
    private readonly Action<string> _notify;

    public StockMonitor(int threshold, Action<string> notify)
    {
        if (threshold <= 0)
            throw new ArgumentOutOfRangeException(nameof(threshold));
        Threshold = threshold;
        _notify = notify ?? throw new ArgumentNullException(nameof(notify));
    }

    public int Threshold { get; }

    public int WatchedCount => _watched.Count;

    public void Watch(Product product)
    {
        if (_watched.Contains(product))
            return;
        product.StockChanged += OnStockChanged;      // підписка
        _watched.Add(product);
    }

    public void Unwatch(Product product)
    {
        if (_watched.Remove(product))
            product.StockChanged -= OnStockChanged;  // відписка
    }

    private void OnStockChanged(object? sender, StockChangedEventArgs e)
    {
        if (e.NewQuantity == 0)
            _notify($"[ЗАКІНЧИВСЯ] «{e.Product.Name}»: {e.OldQuantity} → 0 шт.");
        else if (e.NewQuantity < Threshold && e.Delta < 0)
            _notify($"[НИЗЬКИЙ ЗАЛИШОК] «{e.Product.Name}»: {e.OldQuantity} → " +
                    $"{e.NewQuantity} шт. (поріг {Threshold})");
        else if (e.OldQuantity < Threshold && e.NewQuantity >= Threshold)
            _notify($"[ПОПОВНЕНО] «{e.Product.Name}»: {e.OldQuantity} → " +
                    $"{e.NewQuantity} шт.");
    }

    /// <summary>Відписується від усіх товарів (кінець життя монітора).</summary>
    public void Dispose()
    {
        foreach (Product product in _watched)
            product.StockChanged -= OnStockChanged;
        _watched.Clear();
    }
}
