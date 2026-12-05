using EventApi.Models;
using Xunit;

namespace EventApi.Tests;

/// <summary>
/// Тесты сущности <see cref="Booking"/>.
/// </summary>
public class BookingEntityTests
{
    [Fact]
    public void CreatePending_SetsPendingStatusAndMetadata()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        var before = DateTime.UtcNow;

        // Act
        var booking = Booking.CreatePending(eventId);

        // Assert
        Assert.NotEqual(Guid.Empty, booking.Id);
        Assert.Equal(eventId, booking.EventId);
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Null(booking.ProcessedAt);
        Assert.InRange(booking.CreatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void Confirm_SetsConfirmedStatusAndProcessedAt()
    {
        // Arrange
        var booking = Booking.CreatePending(Guid.NewGuid());
        var processedAt = DateTime.UtcNow;

        // Act
        booking.Confirm(processedAt);

        // Assert
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.Equal(processedAt, booking.ProcessedAt);
    }

    [Fact]
    public void Reject_SetsRejectedStatusAndProcessedAt()
    {
        // Arrange
        var booking = Booking.CreatePending(Guid.NewGuid());
        var processedAt = DateTime.UtcNow;

        // Act
        booking.Reject(processedAt);

        // Assert
        Assert.Equal(BookingStatus.Rejected, booking.Status);
        Assert.Equal(processedAt, booking.ProcessedAt);
    }
}
