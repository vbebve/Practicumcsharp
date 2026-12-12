using Practicum.Models;


using Practicum.Interfaces;
using System.Collections.Concurrent;


namespace Practicum.Realizations
{
    public class InMemoryEventRepository : IEventRepository
    {
        private readonly ConcurrentDictionary<Guid, Event> _events = new();


        public bool TryAdd(Event eventItem)
        {

            if (eventItem.Id == Guid.Empty)
                eventItem.Id = Guid.NewGuid();

            return _events.TryAdd(eventItem.Id, eventItem);
        }


        public Event? GetEvent(Guid id)
        {
            return _events.TryGetValue(id, out var eventItem) ? eventItem : null;
        }

        public IEnumerable<Event> GetEvents()
        {
            return _events.Values.OrderBy(e => e.Title).ToArray();
        }

        public bool TryDelete(Guid id)
        {
            return _events.TryRemove(id, out _);
        }

        public bool TryUpdate(Event eventItem)
        {
            if (!_events.TryGetValue(eventItem.Id, out var existingEvent))
                return false;

            return _events.TryUpdate(
                eventItem.Id,
                eventItem,
                existingEvent);
        }
    }
}
