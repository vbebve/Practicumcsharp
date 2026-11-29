using Practicum.Interfaces;
using Practicum.Models;

namespace Practicum.Realizations
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repository;
        private readonly IEventService _eventService;

        public BookingService(
            IBookingRepository repository,
            IEventService eventService)
        {
            _repository = repository;
            _eventService = eventService;
        }

        public Task<Booking> CreateBookingAsync(int eventId)
        {
            var existingEvent = _eventService.GetById(eventId);

            if (existingEvent == null)
                throw new KeyNotFoundException(
                    $"Event with ID {eventId} not found.");

            var booking = new Booking
            {
                EventId = eventId
            };

            _repository.Add(booking);

            return Task.FromResult(booking);
        }

        public Task<Booking?> GetBookingByIdAsync(Guid bookingId)
        {
            var booking = _repository.GetById(bookingId);

            return Task.FromResult(booking);
        }

        public Task ConfirmBookingAsync(Guid bookingId)
        {
            var booking = GetExistingBooking(bookingId);

            booking.Status = BookingStatus.Confirmed;
            booking.ProcessedAt = DateTime.UtcNow;

            _repository.Update(booking);

            return Task.CompletedTask;
        }

        public Task RejectBookingAsync(Guid bookingId)
        {
            var booking = GetExistingBooking(bookingId);

            booking.Status = BookingStatus.Rejected;
            booking.ProcessedAt = DateTime.UtcNow;

            _repository.Update(booking);

            return Task.CompletedTask;
        }

        private Booking GetExistingBooking(Guid bookingId)
        {
            return _repository.GetById(bookingId)
                ?? throw new KeyNotFoundException(
                    $"Booking with ID {bookingId} not found.");
        }
    }
}