namespace ShopApp.Common;

/// <summary>
/// Узагальнений результат однієї операції: ознака успіху,
/// значення типу T (для успішної операції) та текстове повідомлення.
/// </summary>
public sealed class OperationResult<T>
{
    private OperationResult(bool isSuccess, T? value, string message)
    {
        IsSuccess = isSuccess;
        Value = value;
        Message = message;
    }

    public bool IsSuccess { get; }

    public T? Value { get; }

    public string Message { get; }

    public static OperationResult<T> Success(T value,
                                             string message = "Операцію виконано") =>
        new(true, value, message);

    public static OperationResult<T> Failure(string message) =>
        new(false, default, message);

    public override string ToString() =>
        IsSuccess ? $"[OK]      {Message}" : $"[ПОМИЛКА] {Message}";
}
