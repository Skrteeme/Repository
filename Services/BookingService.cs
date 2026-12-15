using EventApi.Contracts;
using EventApi.DataAccess;
using EventApi.Exceptions;
using EventApi.Mapping;
using EventApi.Models;

namespace EventApi.Services;

/// <summary>
/// Реализация сервиса <see cref="IBookingService"/>.
/// Бизнес-логика бронирования отделена от HTTP-эндпоинтов и хранилища.
/// </summary>
public class BookingService : IBookingService
{
    private readonly IEventService _eventService;
    private readonly InMemoryBookingStore _store;

    // Защищает критическую секцию создания брони: проверку доступных мест и создание брони.
    private readonly object _bookingLock = new();

    public BookingService(IEventService eventService, InMemoryBookingStore store)
    {
        _eventService = eventService;
        _store = store;
    }

    public Task<BookingInfo> CreateBookingAsync(Guid eventId)
    {
        // Критическая секция: только один поток одновременно проверяет места и создаёт бронь,
        // поэтому количество броней не может превысить количество мест.
        lock (_bookingLock)
        {
            // Бронь можно создать только для существующего события.
            if (_eventService.GetById(eventId) is null)
            {
                throw new NotFoundException($"Событие с id '{eventId}' не найдено.");
            }

            // Проверка и резервирование места выполняются как единая атомарная операция.
            if (!_eventService.TryReserveSeats(eventId))
            {
                throw new NoAvailableSeatsException("No available seats for this event");
            }

            var booking = Booking.CreatePending(eventId);
            _store.Add(booking);

            return Task.FromResult(BookingMapper.ToInfo(booking));
        }
    }

    public Task<BookingInfo?> GetBookingByIdAsync(Guid bookingId)
    {
        var booking = _store.GetById(bookingId);
        var result = booking is null ? null : BookingMapper.ToInfo(booking);

        return Task.FromResult(result);
    }
}
