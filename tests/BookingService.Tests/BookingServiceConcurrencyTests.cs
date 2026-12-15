using EventApi.Exceptions;
using Xunit;

namespace EventApi.Tests;

/// <summary>
/// Тесты конкурентного создания броней и защиты от овербукинга.
/// Используют реальный параллелизм (<see cref="Task.Run"/> + <see cref="Task.WhenAll"/>).
/// </summary>
public class BookingServiceConcurrencyTests
{
    private const int OverbookingSeatCount = 5;
    private const int OverbookingAttempts = 20;
    private const int UniqueIdSeatCount = 10;

    [Fact]
    public async Task CreateBookingAsync_ConcurrentRequests_DoNotOverbook()
    {
        // Arrange
        var (service, eventService, _) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService, OverbookingSeatCount);

        // Act
        var tasks = Enumerable.Range(0, OverbookingAttempts)
            .Select(_ => Task.Run(async () =>
            {
                try
                {
                    await service.CreateBookingAsync(eventId);
                    return true;
                }
                catch (NoAvailableSeatsException)
                {
                    return false;
                }
            }))
            .ToArray();

        var results = await Task.WhenAll(tasks);

        // Assert
        Assert.Equal(OverbookingSeatCount, results.Count(success => success));
        Assert.Equal(OverbookingAttempts - OverbookingSeatCount, results.Count(success => !success));

        var stored = eventService.GetById(eventId);
        Assert.NotNull(stored);
        Assert.Equal(0, stored!.AvailableSeats);
    }

    [Fact]
    public async Task CreateBookingAsync_ConcurrentRequests_ProduceUniqueIds()
    {
        // Arrange
        var (service, eventService, _) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService, UniqueIdSeatCount);

        // Act
        var tasks = Enumerable.Range(0, UniqueIdSeatCount)
            .Select(_ => Task.Run(() => service.CreateBookingAsync(eventId)))
            .ToArray();

        var bookings = await Task.WhenAll(tasks);

        // Assert
        Assert.Equal(UniqueIdSeatCount, bookings.Select(b => b.Id).Distinct().Count());
        Assert.Equal(UniqueIdSeatCount, bookings.Select(b => b.Id).Count(id => id != Guid.Empty));
    }
}
