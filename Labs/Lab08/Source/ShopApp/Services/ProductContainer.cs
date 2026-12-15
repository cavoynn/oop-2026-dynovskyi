using ShopApp.Models;

namespace ShopApp.Services;

/// <summary>
/// Узагальнений контейнер товарів. Зберігає товари в Dictionary за
/// ідентифікатором, який контейнер призначає автоматично.
/// Обмеження where T : Product дає доступ до властивостей товару.
/// </summary>
public class ProductContainer<T> where T : Product
{
    private readonly Dictionary<int, T> _items = new();
    private int _nextId = 1;

    public int Count => _items.Count;

    /// <summary>Каталог лише для читання: ідентифікатор → товар.</summary>
    public IReadOnlyDictionary<int, T> Items => _items;

    /// <summary>Додає товар і повертає призначений йому ідентифікатор.</summary>
    public int Add(T product)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (_items.ContainsValue(product))
            throw new InvalidOperationException($"«{product.Name}» уже є в каталозі.");

        int id = _nextId++;
        _items.Add(id, product);
        return id;
    }

    public bool Remove(int id) => _items.Remove(id);

    public bool TryGet(int id, out T? product) => _items.TryGetValue(id, out product);

    public T this[int id] => _items.TryGetValue(id, out T? product)
        ? product
        : throw new KeyNotFoundException($"Товар з ID {id} не знайдено.");

    /// <summary>Ітератор: товари заданої категорії.</summary>
    public IEnumerable<T> GetByCategory(string category)
    {
        foreach (T product in _items.Values)
        {
            if (product.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                yield return product;
        }
    }

    /// <summary>Ітератор: товари, які зараз є на складі.</summary>
    public IEnumerable<T> GetInStock()
    {
        foreach (T product in _items.Values)
        {
            if (product.IsInStock)
                yield return product;
        }
    }

    /// <summary>Ітератор: товари конкретного похідного типу.</summary>
    public IEnumerable<TResult> GetOfType<TResult>() where TResult : T
    {
        foreach (T product in _items.Values)
        {
            if (product is TResult typed)
                yield return typed;
        }
    }

    /// <summary>Узагальнений пошук за довільною умовою.</summary>
    public static IEnumerable<TItem> Find<TItem>(IEnumerable<TItem> items,
                                                 Func<TItem, bool> predicate)
    {
        foreach (TItem item in items)
        {
            if (predicate(item))
                yield return item;
        }
    }
}
