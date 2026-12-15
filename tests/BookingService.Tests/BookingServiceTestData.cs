using EventApi.Contracts;
using EventApi.DataAccess;
using EventApi.Services;

namespace EventApi.Tests;

/// <summary>
/// Вспомогательные методы для подготовки тестовых данных сервиса бронирований.
/// </summary>
internal static class BookingServiceTestData
{
    /// <summary>
    /// Базовая дата, от которой отсчитываются события в тестах.
    /// </summary>
    public static readonly DateTime BaseDate = new(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);

    public static EventRequest EventRequest(string title, DateTime startAt, DateTime endAt, int totalSeats = 100) =>
        new()
        {
            Title = title,
            StartAt = startAt,
            EndAt = endAt,
            TotalSeats = totalSeats
        };

    /// <summary>
    /// Создаёт <see cref="BookingService"/> вместе с реальными in-memory зависимостями.
    /// </summary>
    public static (BookingService Service, EventService EventService, InMemoryBookingStore Store) CreateSut()
    {
        var eventService = new EventService();
        var store = new InMemoryBookingStore();
        var service = new BookingService(eventService, store);
        return (service, eventService, store);
    }

    /// <summary>
    /// Создаёт событие с заданной ёмкостью и возвращает его идентификатор.
    /// </summary>
    public static Guid CreateEvent(EventService eventService, int totalSeats = 100, string title = "Конференция")
    {
        var created = eventService.Create(EventRequest(title, BaseDate, BaseDate.AddHours(8), totalSeats));
        return created.Id;
    }
}
