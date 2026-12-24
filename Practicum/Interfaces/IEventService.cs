using Practicum.DTOs;
using Practicum.Models;

namespace Practicum.Interfaces;

public interface IEventService
{
    PaginatedResult<Event> GetAll(string? title, DateTime? startAt, DateTime? endAt, int page, int pageSize);

    EventInfo? GetById(Guid id);

    Event CreateEvent(CreateEventDto e);

    bool Update(Guid id, UpdateEventDto uED);

    bool Delete(Guid id);
}