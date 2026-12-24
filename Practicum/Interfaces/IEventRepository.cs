using Practicum.Models;
namespace Practicum.Interfaces
{
    public interface IEventRepository
    {
        bool TryAdd (Event e);

        Event? GetEvent (Guid id);

        public IEnumerable<Event> GetEvents();

        bool TryDelete (Guid id);
        bool TryUpdate (Event e);
    }
}
