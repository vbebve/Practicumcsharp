
using Microsoft.AspNetCore.Mvc;
using Practicum.DTOs;
using Practicum.Exceptions;
using Practicum.Interfaces;
using Practicum.Models;

namespace Practicum.Controllers;

[ApiController]
[Route("events")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly IBookingService _bookingService;

    public EventsController(
        IEventService eventService,
        IBookingService bookingService)
    {
        _eventService = eventService;
        _bookingService = bookingService;
    }

    // GET /events
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? title,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = _eventService.GetAll(title, from, to, page, pageSize);
        return Ok(result);
    }

    // GET /events/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var eventInfo = _eventService.GetById(id);

        if (eventInfo == null)
            return NotFound();

        return Ok(eventInfo);
    }

    // POST /events
    [HttpPost]
    public IActionResult Create([FromBody] CreateEventDto newEventDto)
    {
        var newEvent = new Event
        {
            Title = newEventDto.Title,
            Description = newEventDto.Description,
            TotalSeats = newEventDto.TotalSeats,
            AvailableSeats = newEventDto.TotalSeats,
            StartAt = newEventDto.StartAt,
            EndAt = newEventDto.EndAt
        };

        var createdEvent = _eventService.CreateEvent(newEvent);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdEvent.Id },
            createdEvent);
    }

    // POST /events/{id}/book
    [HttpPost("{eventId:guid}/book")]
    public async Task<IActionResult> CreateBooking(Guid eventId, int? bookingSeats)
    {

        // Создаём бронирование
        try
        {
            var booking = await _bookingService.CreateBookingAsync(eventId);

            return AcceptedAtAction(
            nameof(BookingsController.GetBookingById),
            "Bookings",
            new { id = booking.Id },
            new
            {
                booking.Id,
                booking.EventId,
                booking.Status,
                booking.CreatedAt
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (NoAvailableSeatsException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        // Возвращаем 202 Accepted и ссылку на бронирование
        
    }

    // PUT /events/{id}
    [HttpPut("{id}")]
    public IActionResult Update(
        Guid id,
        [FromBody] UpdateEventDto updatedEventDto)
    {
        var updatedEvent = new Event
        {
            Title = updatedEventDto.Title,
            Description = updatedEventDto.Description,
            StartAt = updatedEventDto.StartAt,
            EndAt = updatedEventDto.EndAt
        };

        var result = _eventService.Update(id, updatedEvent);

        if (!result)
            return NotFound();

        return NoContent();
    }

    // DELETE /events/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var result = _eventService.Delete(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}
