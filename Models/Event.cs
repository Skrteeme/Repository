namespace EventApi.Models;

/// <summary>
/// Событие.
/// </summary>
public class Event
{
    /// <summary>
    /// Уникальный идентификатор события.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название события.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание события.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Дата и время начала события.
    /// </summary>
    public DateTime StartAt { get; set; }

    /// <summary>
    /// Дата и время окончания события.
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// Общее количество мест на событии.
    /// </summary>
    public int TotalSeats { get; set; }

    /// <summary>
    /// Текущее количество свободных мест. При создании равно <see cref="TotalSeats"/>.
    /// </summary>
    public int AvailableSeats { get; set; }

    /// <summary>
    /// Пытается зарезервировать указанное количество мест.
    /// </summary>
    /// <param name="count">Количество мест для резервирования.</param>
    /// <returns><c>true</c>, если мест достаточно и они зарезервированы; иначе <c>false</c>.</returns>
    public bool TryReserveSeats(int count = 1)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "Количество мест должно быть положительным.");
        }

        if (AvailableSeats < count)
        {
            return false;
        }

        AvailableSeats -= count;
        return true;
    }

    /// <summary>
    /// Освобождает указанное количество ранее зарезервированных мест.
    /// Количество свободных мест не может превысить <see cref="TotalSeats"/>.
    /// </summary>
    /// <param name="count">Количество мест для освобождения.</param>
    public void ReleaseSeats(int count = 1)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "Количество мест должно быть положительным.");
        }

        AvailableSeats = Math.Min(TotalSeats, AvailableSeats + count);
    }
}
