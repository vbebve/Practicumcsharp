using Practicum.Interfaces;
using Practicum.Models;
using System.Collections.Concurrent;

namespace Practicum.Realizations
{
    public class InMemoryBookingRepository : IBookingRepository
    {
        private readonly ConcurrentDictionary<Guid, Booking> _bookings = new();

        public void Add(Booking booking)
        {
            _bookings.TryAdd(booking.Id, booking);
        }

        public Booking? GetById(Guid bookingId)
        {
            _bookings.TryGetValue(bookingId, out var booking);

            return booking;
        }
        public IEnumerable<Booking> GetAllBookings()
        {
            return _bookings.Values.ToArray();
        }

        public List<Booking> GetPendingBookings()
        {
            return _bookings.Values
                .Where(b => b.Status == BookingStatus.Pending)
                .ToList();
        }

        public void Update(Booking booking)
        {
            _bookings[booking.Id] = booking;
        }
    }
}