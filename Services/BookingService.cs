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

    public BookingService(IEventService eventService, InMemoryBookingStore store)
    {
        _eventService = eventService;
        _store = store;
    }

    public Task<BookingInfo> CreateBookingAsync(Guid eventId)
    {
        // Бронь можно создать только для существующего события.
        var eventEntity = _eventService.GetById(eventId);
        if (eventEntity is null)
        {
            throw new NotFoundException($"Событие с id '{eventId}' не найдено.");
        }

        var booking = Booking.CreatePending(eventId);
        _store.Add(booking);

        return Task.FromResult(BookingMapper.ToInfo(booking));
    }

    public Task<BookingInfo?> GetBookingByIdAsync(Guid bookingId)
    {
        var booking = _store.GetById(bookingId);
        var result = booking is null ? null : BookingMapper.ToInfo(booking);

        return Task.FromResult(result);
    }
}
