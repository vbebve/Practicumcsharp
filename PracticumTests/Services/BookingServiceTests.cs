
using Moq;
using Practicum.Exceptions;
using Practicum.Interfaces;
using Practicum.Models;
using Practicum.Realizations;
using Xunit;
using System.Collections.Concurrent;

namespace Practicum.Tests.Services;

public class BookingServiceTests
{
    private readonly InMemoryBookingRepository _bookingRepository;
    private readonly InMemoryEventRepository _eventRepository;

    private readonly Mock<IEventService> _eventServiceMock = new();

    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _bookingRepository = new InMemoryBookingRepository();
        _eventRepository = new InMemoryEventRepository();

        _service = new BookingService(
            _bookingRepository,
            _eventServiceMock.Object,
            _eventRepository);
    }

    // Вспомогательный метод создания события
    private Event CreateTestEvent(int totalSeats)
    {
        var eventItem = new Event
        {
            Title = "Test event",
            TotalSeats = totalSeats,
            AvailableSeats = totalSeats,
            StartAt = DateTime.UtcNow.AddDays(1),
            EndAt = DateTime.UtcNow.AddDays(2)
        };

        _eventRepository.TryAdd(eventItem);

        return eventItem;
    }

    // --------------------------------
    // Создание бронирований
    // --------------------------------

    [Fact]
    public async Task CreateBookingAsync_ExistingEvent_ReturnsPendingBooking()
    {
        // Arrange
        var eventItem = CreateTestEvent(5);

        // Act
        var result = await _service.CreateBookingAsync(eventItem.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(eventItem.Id, result.EventId);
        Assert.Equal(BookingStatus.Pending, result.Status);
        Assert.NotEqual(Guid.Empty, result.Id);

        var savedBooking = _bookingRepository.GetById(result.Id);

        Assert.Same(result, savedBooking);
    }

    [Fact]
    public async Task CreateBookingAsync_MultipleBookings_ReturnsUniqueIds()
    {
        // Arrange
        var eventItem = CreateTestEvent(3);

        // Act
        var bookings = new List<Booking>();

        for (int i = 0; i < 3; i++)
        {
            bookings.Add(
                await _service.CreateBookingAsync(eventItem.Id));
        }

        // Assert
        Assert.Equal(3, bookings.Count);

        Assert.Equal(
            3,
            bookings.Select(b => b.Id).Distinct().Count());

        Assert.Equal(0, eventItem.AvailableSeats);
    }

    [Fact]
    public async Task CreateBookingAsync_DecreasesAvailableSeats()
    {
        // Arrange
        var eventItem = CreateTestEvent(5);

        // Act
        await _service.CreateBookingAsync(eventItem.Id);

        // Assert
        Assert.Equal(4, eventItem.AvailableSeats);
    }

    [Fact]
    public async Task CreateBookingAsync_NoAvailableSeats_ThrowsNoAvailableSeatsException()
    {
        // Arrange
        var eventItem = CreateTestEvent(1);

        await _service.CreateBookingAsync(eventItem.Id);

        // Act & Assert
        await Assert.ThrowsAsync<NoAvailableSeatsException>(
            () => _service.CreateBookingAsync(eventItem.Id));
    }

    [Fact]
    public async Task CreateBookingAsync_NonExistingEvent_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingEventId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.CreateBookingAsync(nonExistingEventId));

        Assert.Empty(_bookingRepository.GetAllBookings());
    }

    [Fact]
    public async Task CreateBookingAsync_DeletedEvent_ThrowsKeyNotFoundException()
    {
        // Arrange
        var eventItem = CreateTestEvent(5);

        // Удаляем событие из хранилища
        var deleted = _eventRepository.TryDelete(eventItem.Id);

        Assert.True(deleted);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.CreateBookingAsync(eventItem.Id));

        Assert.Empty(_bookingRepository.GetAllBookings());
    }

    // --------------------------------
    // Получение бронирований
    // --------------------------------

    [Fact]
    public async Task GetBookingByIdAsync_ExistingId_ReturnsCorrectBooking()
    {
        // Arrange
        var eventItem = CreateTestEvent(5);

        var expectedBooking =
            await _service.CreateBookingAsync(eventItem.Id);

        // Act
        var result = await _service.GetBookingByIdAsync(
            expectedBooking.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Same(expectedBooking, result);
        Assert.Equal(expectedBooking.Id, result.Id);
        Assert.Equal(expectedBooking.EventId, result.EventId);
        Assert.Equal(expectedBooking.Status, result.Status);
    }

    [Fact]
    public async Task GetBookingByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        var bookingId = Guid.NewGuid();

        // Act
        var result = await _service.GetBookingByIdAsync(bookingId);

        // Assert
        Assert.Null(result);
    }

    // --------------------------------
    // Изменение статуса бронирования
    // --------------------------------

    [Fact]
    public void Confirm_SetsConfirmedStatusAndProcessedAt()
    {
        // Arrange
        var booking = new Booking();

        // Act
        booking.Confirm();

        // Assert
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.NotNull(booking.ProcessedAt);
    }

    [Fact]
    public void Reject_SetsRejectedStatusAndProcessedAt()
    {
        // Arrange
        var booking = new Booking();

        // Act
        booking.Reject();

        // Assert
        Assert.Equal(BookingStatus.Rejected, booking.Status);
        Assert.NotNull(booking.ProcessedAt);
    }

    //[Fact]
    //public async Task ConfirmBookingAsync_ExistingBooking_ChangesStatusToConfirmed()
    //{
    //    // Arrange
    //    var eventItem = CreateTestEvent(5);

    //    var booking =
    //        await _service.CreateBookingAsync(eventItem.Id);

    //    // Act
    //    await _service.ConfirmBookingAsync(booking.Id);

    //    // Assert
    //    Assert.Equal(BookingStatus.Confirmed, booking.Status);
    //    Assert.NotNull(booking.ProcessedAt);

    //    Assert.Same(
    //        booking,
    //        _bookingRepository.GetById(booking.Id));
    //}

    //[Fact]
    //public async Task RejectBookingAsync_ExistingBooking_ChangesStatusToRejected()
    //{
    //    // Arrange
    //    var eventItem = CreateTestEvent(5);

    //    var booking =
    //        await _service.CreateBookingAsync(eventItem.Id);

    //    // Act
    //    await _service.RejectBookingAsync(booking.Id);

    //    // Assert
    //    Assert.Equal(BookingStatus.Rejected, booking.Status);
    //    Assert.NotNull(booking.ProcessedAt);
    //}

    [Fact]
    public async Task RejectBooking_ReleasesSeat_AndAllowsNewBooking()
    {
        // Arrange
        var eventItem = CreateTestEvent(1);

        var firstBooking =
            await _service.CreateBookingAsync(eventItem.Id);

        // Act
        firstBooking.Reject();

        eventItem.ReleaseSeats();

        var secondBooking =
            await _service.CreateBookingAsync(eventItem.Id);

        // Assert
        Assert.Equal(BookingStatus.Rejected, firstBooking.Status);
        Assert.Equal(BookingStatus.Pending, secondBooking.Status);

        Assert.Equal(0, eventItem.AvailableSeats);
    }

    // --------------------------------
    // Конкурентное создание бронирований
    // --------------------------------

    [Fact]
    public async Task CreateBooking_20ConcurrentRequestsFor5Seats_Only5BookingsSucceed()
    {
        // Arrange
        var eventItem = CreateTestEvent(5);

        var successfulBookings = new ConcurrentBag<Booking>();
        var rejectedRequests = 0;

        // Act
        var tasks = Enumerable.Range(0, 20)
            .Select(_ => Task.Run(async () =>
            {
                try
                {
                    var booking =
                        await _service.CreateBookingAsync(eventItem.Id);

                    successfulBookings.Add(booking);
                }
                catch (NoAvailableSeatsException)
                {
                    Interlocked.Increment(ref rejectedRequests);
                }
            }));

        await Task.WhenAll(tasks);

        // Assert
        Assert.Equal(5, successfulBookings.Count);
        Assert.Equal(15, rejectedRequests);
        Assert.Equal(0, eventItem.AvailableSeats);

        Assert.Equal(
            5,
            _bookingRepository.GetAllBookings().Count());
    }

    [Fact]
    public async Task CreateBooking_10ConcurrentRequestsFor10Seats_AllIdsAreUnique()
    {
        // Arrange
        var eventItem = CreateTestEvent(10);

        var successfulBookings = new ConcurrentBag<Booking>();

        // Act
        var tasks = Enumerable.Range(0, 10)
            .Select(_ => Task.Run(async () =>
            {
                var booking =
                    await _service.CreateBookingAsync(eventItem.Id);

                successfulBookings.Add(booking);
            }));

        await Task.WhenAll(tasks);

        // Assert
        Assert.Equal(10, successfulBookings.Count);

        var uniqueIds = successfulBookings
            .Select(b => b.Id)
            .Distinct()
            .Count();

        Assert.Equal(10, uniqueIds);
        Assert.Equal(0, eventItem.AvailableSeats);
    }
}
