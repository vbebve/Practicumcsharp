using Practicum.Interfaces;
using Practicum.Models;
using Practicum.DTOs;
using System.Collections.Concurrent;

namespace Practicum.Realizations;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    public EventService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public PaginatedResult<Event> GetAll(string? title, DateTime? startAt, DateTime? endAt, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = _eventRepository.GetEvents();


        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(e => e.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        
        if (startAt.HasValue)
            query = query.Where(e => e.StartAt >= startAt.Value);
        
        if (endAt.HasValue)
            query = query.Where(e => e.EndAt <= endAt.Value);

        var totalCount = query.Count();
        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PaginatedResult<Event>
        {
            TotalCount = totalCount,
            Items = items,
            Page = page,
            PageSize = pageSize
        };
    }

    public EventInfo? GetById(Guid id)
    {
        var existingEvent = _eventRepository.GetEvent(id);
        if (existingEvent == null)
            return null;

        return new EventInfo
        {
            Id = existingEvent.Id,
            Title = existingEvent.Title,
            Description = existingEvent.Description,
            TotalSeats = existingEvent.TotalSeats,
            AvailableSeats = existingEvent.AvailableSeats,
            StartAt = existingEvent.StartAt,
            EndAt = existingEvent.EndAt
        };
    }


    public Event CreateEvent(CreateEventDto newEvent)
    {

        Event createdEvent = Event.Create(newEvent);
        var isAdded = _eventRepository.TryAdd(createdEvent);

        if (!isAdded)
            throw new InvalidOperationException("Не удалось создать событие.");

        return createdEvent;
    }

    public bool Update(Guid id, UpdateEventDto updatedEventDto)
    {
        var existingEvent = _eventRepository.GetEvent(id);

        if (existingEvent == null)
            return false;

        existingEvent.UpdateDetails(
            updatedEventDto.Title,
            updatedEventDto.Description,
            updatedEventDto.StartAt,
            updatedEventDto.EndAt);

        return _eventRepository.TryUpdate(existingEvent);
    }

    public bool Delete(Guid id)
    {
       return _eventRepository.TryDelete(id);
    }
}