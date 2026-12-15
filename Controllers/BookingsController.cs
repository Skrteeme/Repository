using EventApi.Contracts;
using EventApi.Exceptions;
using EventApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventApi.Controllers;

/// <summary>
/// REST API для работы с бронированиями.
/// </summary>
[ApiController]
[Produces("application/json")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>
    /// Создать бронь для указанного события.
    /// </summary>
    /// <remarks>
    /// Бронь создаётся в статусе <c>Pending</c> и обрабатывается в фоне.
    /// В заголовке <c>Location</c> возвращается ссылка на созданную бронь.
    /// </remarks>
    /// <param name="id">Идентификатор события.</param>
    [HttpPost("events/{id:guid}/book")]
    [ProducesResponseType(typeof(BookingInfo), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(Guid id)
    {
        var booking = await _bookingService.CreateBookingAsync(id);
        return AcceptedAtAction(nameof(GetById), "Bookings", new { id = booking.Id }, booking);
    }

    /// <summary>
    /// Получить текущее состояние брони по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор брони.</param>
    [HttpGet("bookings/{id:guid}")]
    [ProducesResponseType(typeof(BookingInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var booking = await _bookingService.GetBookingByIdAsync(id);
        if (booking is null)
        {
            throw new NotFoundException($"Бронь с id '{id}' не найдена.");
        }

        return Ok(booking);
    }
}
