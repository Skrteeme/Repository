using EventApi.Contracts;

namespace EventApi.Services;

/// <summary>
/// Сервис для работы с бронированиями.
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Создаёт бронь для указанного события в статусе <c>Pending</c>.
    /// </summary>
    /// <param name="eventId">Идентификатор события.</param>
    /// <exception cref="Exceptions.NotFoundException">Событие не найдено.</exception>
    Task<BookingInfo> CreateBookingAsync(Guid eventId);

    /// <summary>
    /// Возвращает бронь по идентификатору или <c>null</c>, если бронь не найдена.
    /// </summary>
    Task<BookingInfo?> GetBookingByIdAsync(Guid bookingId);
}
