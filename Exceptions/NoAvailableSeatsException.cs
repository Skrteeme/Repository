namespace EventApi.Exceptions;

/// <summary>
/// Исключение, сигнализирующее об отсутствии свободных мест на событии.
/// Перехватывается middleware и преобразуется в ответ <c>409 Conflict</c>.
/// </summary>
public class NoAvailableSeatsException : Exception
{
    public NoAvailableSeatsException(string message)
        : base(message)
    {
    }
}
