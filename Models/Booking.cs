namespace EventApi.Models;

/// <summary>
/// Бронирование события.
/// </summary>
public class Booking
{
    /// <summary>
    /// Уникальный идентификатор брони.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Идентификатор события, к которому относится бронь.
    /// </summary>
    public Guid EventId { get; set; }

    /// <summary>
    /// Текущий статус брони.
    /// </summary>
    public BookingStatus Status { get; set; }

    /// <summary>
    /// Дата и время создания брони.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Дата и время обработки брони (заполняется после смены статуса).
    /// </summary>
    public DateTime? ProcessedAt { get; set; }

    /// <summary>
    /// Создаёт новую бронь в статусе <see cref="BookingStatus.Pending"/>.
    /// </summary>
    /// <param name="eventId">Идентификатор события.</param>
    public static Booking CreatePending(Guid eventId)
    {
        return new Booking
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Переводит бронь в статус <see cref="BookingStatus.Confirmed"/>.
    /// </summary>
    /// <param name="processedAt">Момент обработки брони.</param>
    public void Confirm(DateTime processedAt)
    {
        Status = BookingStatus.Confirmed;
        ProcessedAt = processedAt;
    }

    /// <summary>
    /// Переводит бронь в статус <see cref="BookingStatus.Rejected"/>.
    /// </summary>
    /// <param name="processedAt">Момент обработки брони.</param>
    public void Reject(DateTime processedAt)
    {
        Status = BookingStatus.Rejected;
        ProcessedAt = processedAt;
    }
}
