using EventApi.DataAccess;
using EventApi.Models;

namespace EventApi.Services;

/// <summary>
/// Фоновый сервис обработки бронирований.
/// Периодически опрашивает хранилище и параллельно обрабатывает брони в статусе
/// <see cref="BookingStatus.Pending"/>: подтверждает их либо отклоняет, если событие
/// было удалено или произошла непредвиденная ошибка.
/// </summary>
public class BookingProcessingService : BackgroundService
{
    // Период опроса хранилища на наличие новых броней.
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(1);

    // Искусственная задержка, имитирующая обращение к внешней системе.
    private static readonly TimeSpan ProcessingDelay = TimeSpan.FromSeconds(2);

    private readonly InMemoryBookingStore _store;
    private readonly IEventService _eventService;
    private readonly ILogger<BookingProcessingService> _logger;

    // Защищает запись в хранилище при параллельной обработке броней.
    // SemaphoreSlim, а не lock: lock нельзя использовать с await внутри заблокированного блока.
    private readonly SemaphoreSlim _processingSemaphore = new(1, 1);

    public BookingProcessingService(
        InMemoryBookingStore store,
        IEventService eventService,
        ILogger<BookingProcessingService> logger)
    {
        _store = store;
        _eventService = eventService;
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
        var pendingBookings = _store.GetPending().ToList();

        // Брони обрабатываются параллельно; запись в хранилище сериализуется семафором.
        var tasks = pendingBookings.Select(booking => ProcessBookingAsync(booking, stoppingToken));
        await Task.WhenAll(tasks);
    }

    private async Task ProcessBookingAsync(Booking booking, CancellationToken stoppingToken)
    {
        _logger.LogInformation("Начата обработка брони {BookingId}.", booking.Id);

        // Имитация обращения к внешней системе выполняется до захвата семафора,
        // поэтому задержки разных броней идут параллельно.
        await Task.Delay(ProcessingDelay, stoppingToken);

        await _processingSemaphore.WaitAsync(stoppingToken);
        try
        {
            // Событие могло быть удалено к моменту обработки — тогда бронь отклоняется.
            if (_eventService.GetById(booking.EventId) is null)
            {
                _store.TryMarkProcessed(booking.Id, BookingStatus.Rejected, DateTime.UtcNow);
                _logger.LogWarning(
                    "Событие {EventId} для брони {BookingId} не найдено — бронь отклонена.",
                    booking.EventId,
                    booking.Id);
                return;
            }

            _store.TryMarkProcessed(booking.Id, BookingStatus.Confirmed, DateTime.UtcNow);
            _logger.LogInformation("Бронь {BookingId} подтверждена.", booking.Id);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Непредвиденная ошибка при обработке брони {BookingId} — бронь отклонена.",
                booking.Id);

            // Отклоняем бронь и возвращаем место в пул.
            _store.TryMarkProcessed(booking.Id, BookingStatus.Rejected, DateTime.UtcNow);
            _eventService.ReleaseSeats(booking.EventId);
        }
        finally
        {
            _processingSemaphore.Release();
        }
    }
}
