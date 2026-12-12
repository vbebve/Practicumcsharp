using Practicum.Models;

namespace Practicum.Interfaces
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(Guid eventId);

        Task<Booking?> GetBookingByIdAsync(Guid bookingId);

        Task <IEnumerable<Booking>> GetAllBookingsAsync();

        //Task ConfirmBookingAsync(Guid bookingId);

        //Task RejectBookingAsync(Guid bookingId);
    }
}