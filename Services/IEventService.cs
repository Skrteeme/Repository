using EventApi.Contracts;

namespace EventApi.Services;

/// <summary>
/// Сервис для работы с событиями.
/// </summary>
public interface IEventService
{
    /// <summary>
    /// Возвращает страницу событий, отфильтрованных по параметрам <paramref name="filter"/>.
    /// </summary>
    PaginatedResult<EventResponse> GetAll(EventFilter filter);

    /// <summary>
    /// Возвращает событие по идентификатору.
    /// </summary>
    EventResponse? GetById(Guid id);

    /// <summary>
    /// Создаёт новое событие.
    /// </summary>
    EventResponse Create(EventRequest request);

    /// <summary>
    /// Обновляет событие целиком.
    /// </summary>
    EventResponse? Update(Guid id, EventRequest request);

    /// <summary>
    /// Удаляет событие. Возвращает true, если событие было найдено и удалено.
    /// </summary>
    bool Delete(Guid id);

    /// <summary>
    /// Пытается зарезервировать места на событии.
    /// </summary>
    /// <returns><c>true</c>, если событие найдено и мест достаточно; иначе <c>false</c>.</returns>
    bool TryReserveSeats(Guid eventId, int count = 1);

    /// <summary>
    /// Освобождает ранее зарезервированные места на событии (например, при отклонении брони).
    /// Если событие не найдено, вызов не выполняет никаких действий.
    /// </summary>
    void ReleaseSeats(Guid eventId, int count = 1);
}
