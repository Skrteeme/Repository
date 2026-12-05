using EventApi.Exceptions;
using EventApi.Models;
using Xunit;

namespace EventApi.Tests;

/// <summary>
/// Тесты бизнес-логики <see cref="Services.BookingService"/>.
/// </summary>
public class BookingServiceTests
{
    [Fact]
    public async Task CreateBookingAsync_ExistingEvent_ReturnsPendingBooking()
    {
        // Arrange
        var (service, eventService, _) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService);

        // Act
        var booking = await service.CreateBookingAsync(eventId);

        // Assert
        Assert.NotEqual(Guid.Empty, booking.Id);
        Assert.Equal(eventId, booking.EventId);
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.NotEqual(default, booking.CreatedAt);
        Assert.Null(booking.ProcessedAt);
    }

    [Fact]
    public async Task CreateBookingAsync_MultipleBookingsForSameEvent_HaveUniqueIds()
    {
        // Arrange
        var (service, eventService, _) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService);

        // Act
        var first = await service.CreateBookingAsync(eventId);
        var second = await service.CreateBookingAsync(eventId);

        // Assert
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(eventId, first.EventId);
        Assert.Equal(eventId, second.EventId);
        Assert.Equal(BookingStatus.Pending, first.Status);
        Assert.Equal(BookingStatus.Pending, second.Status);
    }

    [Fact]
    public async Task GetBookingByIdAsync_ExistingBooking_ReturnsCorrectInfo()
    {
        // Arrange
        var (service, eventService, _) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService);
        var created = await service.CreateBookingAsync(eventId);

        // Act
        var found = await service.GetBookingByIdAsync(created.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(created.Id, found!.Id);
        Assert.Equal(eventId, found.EventId);
        Assert.Equal(BookingStatus.Pending, found.Status);
    }

    [Fact]
    public async Task GetBookingByIdAsync_ReflectsStatusChange_ToConfirmed()
    {
        // Arrange
        var (service, eventService, store) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService);
        var created = await service.CreateBookingAsync(eventId);
        var processedAt = DateTime.UtcNow;

        // Act
        store.TryMarkProcessed(created.Id, BookingStatus.Confirmed, processedAt);
        var found = await service.GetBookingByIdAsync(created.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(BookingStatus.Confirmed, found!.Status);
        Assert.Equal(processedAt, found.ProcessedAt);
    }

    [Fact]
    public async Task GetBookingByIdAsync_ReflectsStatusChange_ToRejected()
    {
        // Arrange
        var (service, eventService, store) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService);
        var created = await service.CreateBookingAsync(eventId);
        var processedAt = DateTime.UtcNow;

        // Act
        store.TryMarkProcessed(created.Id, BookingStatus.Rejected, processedAt);
        var found = await service.GetBookingByIdAsync(created.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(BookingStatus.Rejected, found!.Status);
        Assert.Equal(processedAt, found.ProcessedAt);
    }

    [Fact]
    public async Task CreateBookingAsync_NonExistentEvent_ThrowsNotFoundException()
    {
        // Arrange
        var (service, _, _) = BookingServiceTestData.CreateSut();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.CreateBookingAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateBookingAsync_DeletedEvent_ThrowsNotFoundException()
    {
        // Arrange
        var (service, eventService, _) = BookingServiceTestData.CreateSut();
        var eventId = BookingServiceTestData.CreateEvent(eventService);
        eventService.Delete(eventId);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.CreateBookingAsync(eventId));
    }

    [Fact]
    public async Task GetBookingByIdAsync_UnknownId_ReturnsNull()
    {
        // Arrange
        var (service, _, _) = BookingServiceTestData.CreateSut();

        // Act
        var found = await service.GetBookingByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(found);
    }
}
