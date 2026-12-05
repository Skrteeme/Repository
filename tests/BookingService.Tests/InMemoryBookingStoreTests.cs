using EventApi.DataAccess;
using EventApi.Models;
using Xunit;

namespace EventApi.Tests;

/// <summary>
/// Тесты хранилища броней <see cref="InMemoryBookingStore"/>.
/// </summary>
public class InMemoryBookingStoreTests
{
    [Fact]
    public void Add_ThenGetById_ReturnsStoredBooking()
    {
        // Arrange
        var store = new InMemoryBookingStore();
        var booking = Booking.CreatePending(Guid.NewGuid());

        // Act
        store.Add(booking);
        var found = store.GetById(booking.Id);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(booking.Id, found!.Id);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        // Arrange
        var store = new InMemoryBookingStore();

        // Act
        var found = store.GetById(Guid.NewGuid());

        // Assert
        Assert.Null(found);
    }

    [Fact]
    public void GetPending_ReturnsOnlyPendingBookings()
    {
        // Arrange
        var store = new InMemoryBookingStore();
        var pending = Booking.CreatePending(Guid.NewGuid());
        var confirmed = Booking.CreatePending(Guid.NewGuid());
        confirmed.Confirm(DateTime.UtcNow);

        store.Add(pending);
        store.Add(confirmed);

        // Act
        var result = store.GetPending();

        // Assert
        Assert.Single(result);
        Assert.Equal(pending.Id, result[0].Id);
    }

    [Fact]
    public void TryMarkProcessed_ExistingBooking_ConfirmsAndSetsProcessedAt()
    {
        // Arrange
        var store = new InMemoryBookingStore();
        var booking = Booking.CreatePending(Guid.NewGuid());
        store.Add(booking);
        var processedAt = DateTime.UtcNow;

        // Act
        var updated = store.TryMarkProcessed(booking.Id, BookingStatus.Confirmed, processedAt);

        // Assert
        Assert.True(updated);
        var stored = store.GetById(booking.Id);
        Assert.NotNull(stored);
        Assert.Equal(BookingStatus.Confirmed, stored!.Status);
        Assert.Equal(processedAt, stored.ProcessedAt);
    }

    [Fact]
    public void TryMarkProcessed_UnknownBooking_ReturnsFalse()
    {
        // Arrange
        var store = new InMemoryBookingStore();

        // Act
        var updated = store.TryMarkProcessed(Guid.NewGuid(), BookingStatus.Confirmed, DateTime.UtcNow);

        // Assert
        Assert.False(updated);
    }
}
