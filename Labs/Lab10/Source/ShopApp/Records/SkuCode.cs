namespace ShopApp.Records;

/// <summary>
/// Робота з кодом SKU формату «КК-ППП-NNNNNN»:
/// КК — код категорії, ППП — префікс бренду/назви, NNNNNN — номер.
/// Частини виділяються індексами (^) та діапазонами (..).
/// </summary>
public static class SkuCode
{
    public const int NumberLength = 6;

    public static string Create(string category, string source, int id)
    {
        string categoryCode = category switch
        {
            "Електроніка" => "EL",
            "Продукти харчування" => "FD",
            "Одяг" => "CL",
            _ => "XX"
        };
        string letters = string.Concat(source.Where(char.IsLetter)).ToUpperInvariant();
        string prefix = letters.Length >= 3 ? letters[..3] : letters.PadRight(3, 'X');
        return $"{categoryCode}-{prefix}-{id.ToString().PadLeft(NumberLength, '0')}";
    }

    /// <summary>Перші два символи — код категорії.</summary>
    public static string CategoryCode(string sku) =>
        sku.Length >= 2 ? sku[..2] : "??";

    /// <summary>Середня частина між першим і останнім дефісом.</summary>
    public static string Prefix(string sku)
    {
        int first = sku.IndexOf('-');
        int last = sku.LastIndexOf('-');
        return first >= 0 && last > first ? sku[(first + 1)..last] : "";
    }

    /// <summary>Останні NumberLength символів — номер; null, якщо код закороткий.</summary>
    public static int? Number(string sku) =>
        sku.Length >= NumberLength && int.TryParse(sku[^NumberLength..], out int n)
            ? n
            : null;

    /// <summary>Остання цифра номера (контроль парності партії).</summary>
    public static char? LastChar(string sku) => sku.Length > 0 ? sku[^1] : null;
}
