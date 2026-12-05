using EventApi.Contracts;
using EventApi.Models;

namespace EventApi.Mapping;

/// <summary>
/// Маппинг между моделью <see cref="Booking"/> и DTO <see cref="BookingInfo"/>.
/// </summary>
public static class BookingMapper
{
    public static BookingInfo ToInfo(Booking entity)
    {
        return new BookingInfo
        {
            Id = entity.Id,
            EventId = entity.EventId,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt,
            ProcessedAt = entity.ProcessedAt
        };
    }
}
