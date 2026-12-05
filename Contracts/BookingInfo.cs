using EventApi.Models;

namespace EventApi.Contracts;

/// <summary>
/// DTO с информацией о бронировании.
/// </summary>
public class BookingInfo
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
}
