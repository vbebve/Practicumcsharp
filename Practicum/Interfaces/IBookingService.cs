using Practicum.Models;

namespace Practicum.Interfaces
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(int eventId);

        Task<Booking?> GetBookingByIdAsync(Guid bookingId);

        Task ConfirmBookingAsync(Guid bookingId);

        Task RejectBookingAsync(Guid bookingId);
    }
}