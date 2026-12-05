using EventApi.Models;

namespace EventApi.DataAccess;

/// <summary>
/// Потокобезопасное хранилище бронирований в памяти приложения.
/// Данные не сохраняются между перезапусками сервиса.
/// </summary>
public class InMemoryBookingStore
{
    private readonly List<Booking> _bookings = [];
    private readonly object _lock = new();

    /// <summary>
    /// Добавляет бронь в хранилище.
    /// </summary>
    public void Add(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);

        lock (_lock)
        {
            _bookings.Add(booking);
        }
    }

    /// <summary>
    /// Возвращает бронь по идентификатору или <c>null</c>, если бронь не найдена.
    /// </summary>
    public Booking? GetById(Guid id)
    {
        lock (_lock)
        {
            return _bookings.FirstOrDefault(b => b.Id == id);
        }
    }

    /// <summary>
    /// Возвращает снимок списка броней в статусе <see cref="BookingStatus.Pending"/>.
    /// </summary>
    public IReadOnlyList<Booking> GetPending()
    {
        lock (_lock)
        {
            return _bookings
                .Where(b => b.Status == BookingStatus.Pending)
                .ToList();
        }
    }

    /// <summary>
    /// Переводит бронь в терминальный статус (<see cref="BookingStatus.Confirmed"/>
    /// или <see cref="BookingStatus.Rejected"/>) и фиксирует момент обработки.
    /// </summary>
    /// <returns><c>true</c>, если бронь найдена и обновлена; иначе <c>false</c>.</returns>
    public bool TryMarkProcessed(Guid id, BookingStatus status, DateTime processedAt)
    {
        if (status is not (BookingStatus.Confirmed or BookingStatus.Rejected))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status),
                status,
                "Терминальный статус должен быть Confirmed или Rejected.");
        }

        lock (_lock)
        {
            var booking = _bookings.FirstOrDefault(b => b.Id == id);
            if (booking is null)
            {
                return false;
            }

            if (status == BookingStatus.Confirmed)
            {
                booking.Confirm(processedAt);
            }
            else
            {
                booking.Reject(processedAt);
            }

            return true;
        }
    }
}
