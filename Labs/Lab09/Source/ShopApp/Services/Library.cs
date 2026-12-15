using ShopApp.Interfaces;

namespace ShopApp.Services;

/// <summary>
/// Бібліотека об'єктів для видачі (фонд прокату магазину).
/// Побудована на композиції: містить колекцію об'єктів IBorrowable
/// і працює з ними лише через інтерфейс, не знаючи конкретних класів.
/// </summary>
public class Library
{
    private readonly List<IBorrowable> _items = new();

    public Library(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва не може бути порожньою.", nameof(name));
        Name = name.Trim();
    }

    public string Name { get; }

    public IReadOnlyList<IBorrowable> Items => _items;

    public int Count => _items.Count;

    public void Add(IBorrowable item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Find(item.Name) is not null)
            throw new InvalidOperationException($"«{item.Name}» уже є в бібліотеці.");
        _items.Add(item);
    }

    /// <summary>Пошук за точною назвою (без урахування регістру).</summary>
    public IBorrowable? Find(string name) =>
        _items.FirstOrDefault(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Пошук за частиною назви.</summary>
    public List<IBorrowable> Search(string text) =>
        _items.Where(i => i.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
              .ToList();

    /// <summary>Видаляє об'єкт; видані об'єкти видаляти не можна.</summary>
    public bool Remove(string name)
    {
        IBorrowable? item = Find(name);
        if (item is null)
            return false;
        if (item.IsBorrowed)
            throw new InvalidOperationException(
                $"«{item.Name}» зараз видано, видалити неможливо.");
        return _items.Remove(item);
    }

    public IEnumerable<IBorrowable> GetAvailable() => _items.Where(i => !i.IsBorrowed);

    public IEnumerable<IBorrowable> GetBorrowed() => _items.Where(i => i.IsBorrowed);
}
