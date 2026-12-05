using EventApi.DataAccess;
using EventApi.Models;

namespace EventApi.Services;

/// <summary>
/// Фоновый сервис обработки бронирований.
/// Периодически опрашивает хранилище, имитирует обращение к внешней системе
/// и переводит брони из статуса <see cref="BookingStatus.Pending"/> в <see cref="BookingStatus.Confirmed"/>.
/// </summary>
public class BookingProcessingService : BackgroundService
{
    // Период опроса хранилища на наличие новых броней.
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(1);

    // Искусственная задержка, имитирующая обращение к внешней системе.
    private static readonly TimeSpan ProcessingDelay = TimeSpan.FromSeconds(2);

    private readonly InMemoryBookingStore _store;
    private readonly ILogger<BookingProcessingService> _logger;

    public BookingProcessingService(InMemoryBookingStore store, ILogger<BookingProcessingService> logger)
    {
        _store = store;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Сервис фоновой обработки бронирований запущен.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingBookingsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Штатная остановка приложения — выходим из цикла.
                break;
            }
            catch (Exception exception)
            {
                // Ошибка обработки одной итерации не должна останавливать фоновый сервис.
                _logger.LogError(exception, "Ошибка при обработке бронирований.");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Сервис фоновой обработки бронирований остановлен.");
    }

    private async Task ProcessPendingBookingsAsync(CancellationToken stoppingToken)
    {
        var pending = _store.GetPending();

        foreach (var booking in pending)
        {
            stoppingToken.ThrowIfCancellationRequested();

            _logger.LogInformation("Начата обработка брони {BookingId}.", booking.Id);

            // Имитация обращения к внешней системе.
            await Task.Delay(ProcessingDelay, stoppingToken);

            if (_store.TryMarkProcessed(booking.Id, BookingStatus.Confirmed, DateTime.UtcNow))
            {
                _logger.LogInformation("Бронь {BookingId} подтверждена.", booking.Id);
            }
        }
    }
}
