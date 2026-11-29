
using Microsoft.AspNetCore.Mvc;
using Practicum.Interfaces;
using Practicum.Models;
using Practicum.DTOs;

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
    public IActionResult GetById(int id)
    {
        var eventItem = _eventService.GetById(id);

        if (eventItem == null)
            return NotFound();

        return Ok(eventItem);
    }

    // POST /events
    [HttpPost]
    public IActionResult Create([FromBody] CreateEventDto newEventDto)
    {
        var newEvent = new Event
        {
            Title = newEventDto.Title,
            Description = newEventDto.Description,
            StartAt = newEventDto.StartAt,
            EndAt = newEventDto.EndAt
        };

        var createdEvent = _eventService.Add(newEvent);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdEvent.Id },
            createdEvent);
    }

    // POST /events/{id}/book
    [HttpPost("{id}/book")]
    public async Task<IActionResult> CreateBooking(int id)
    {
        // Проверяем существование события
        var existingEvent = _eventService.GetById(id);

        if (existingEvent == null)
            return NotFound();

        // Создаём бронирование
        var booking = await _bookingService.CreateBookingAsync(existingEvent.Id);

        // Возвращаем 202 Accepted и ссылку на бронирование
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

    // PUT /events/{id}
    [HttpPut("{id}")]
    public IActionResult Update(
        int id,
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
    public IActionResult Delete(int id)
    {
        var result = _eventService.Delete(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}
