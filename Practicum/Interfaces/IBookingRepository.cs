using Practicum.Models;

namespace Practicum.Interfaces
{
    public interface IBookingRepository
    {
        void Add(Booking booking);

        Booking? GetById(Guid bookingId);

        List<Booking> GetPendingBookings();

        IEnumerable<Booking> GetAllBookings();

        void Update(Booking booking);
    }
}