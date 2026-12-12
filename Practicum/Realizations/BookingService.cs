using Microsoft.AspNetCore.Http.HttpResults;
using Practicum.Exceptions;
using Practicum.Interfaces;
using Practicum.Models;

namespace Practicum.Realizations
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repository;
        private readonly IEventService _eventService;
        private readonly IEventRepository _eventRepository;

        private readonly object _bookingLock = new();

        public BookingService(
            IBookingRepository repository,
            IEventService eventService,
            IEventRepository eventRepository)
        {
            _repository = repository;
            _eventService = eventService;
            _eventRepository = eventRepository;
        }
       
        //Создание брони
        public Task<Booking> CreateBookingAsync(Guid eventId)
        {
            lock (_bookingLock)
            {
                var existingEvent = _eventRepository.GetEvent(eventId);

                if (existingEvent == null)
                    throw new KeyNotFoundException(
                        $"Event with ID {eventId} not found.");

                if (!existingEvent.TryReserveSeats())
                    throw new NoAvailableSeatsException();

                var booking = new Booking
                {
                    EventId = eventId
                };

                _repository.Add(booking);

                return Task.FromResult(booking);
            }
        }
        //Получение брони по ID
        public Task<Booking?> GetBookingByIdAsync(Guid bookingId)
        {
            var booking = _repository.GetById(bookingId);

            return Task.FromResult(booking);
        }

        //Получение всех броней
        public Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            var bookings = _repository.GetAllBookings();

            return Task.FromResult(bookings);
        }

        //public Task ConfirmBookingAsync(Guid bookingId)
        //{
        //    var booking = GetExistingBooking(bookingId);

        //    booking.Status = BookingStatus.Confirmed;
        //    booking.ProcessedAt = DateTime.UtcNow;

        //    _repository.Update(booking);

        //    return Task.CompletedTask;
        //}

        //public Task RejectBookingAsync(Guid bookingId)
        //{
        //    var booking = GetExistingBooking(bookingId);

        //    booking.Status = BookingStatus.Rejected;
        //    booking.ProcessedAt = DateTime.UtcNow;

        //    _repository.Update(booking);

        //    return Task.CompletedTask;
        //}

        //private Booking GetExistingBooking(Guid bookingId)
        //{
        //    return _repository.GetById(bookingId)
        //        ?? throw new KeyNotFoundException(
        //            $"Booking with ID {bookingId} not found.");
        //}
    }
}