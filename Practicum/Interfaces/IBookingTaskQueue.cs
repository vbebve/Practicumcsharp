using Practicum.Models;

namespace Practicum.Interfaces
{
    public interface IBookingTaskQueue
    {
        void Enqueue(Booking booking);
        bool TryDequeue(out Booking booking);
    }
}
