
using Moq;
using Practicum.Interfaces;
using Practicum.Models;
using Practicum.Realizations;
using Xunit;

namespace Practicum.Tests.Services;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _repositoryMock = new();
    private readonly Mock<IEventService> _eventServiceMock = new();

    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _service = new BookingService(
            _repositoryMock.Object,
            _eventServiceMock.Object);
    }

    private void SetupExistingEvent(int eventId)
    {
        _eventServiceMock
            .Setup(s => s.GetById(eventId))
            .Returns(new Event { Id = eventId });
    }

    [Fact]
    public async Task CreateBookingAsync_ExistingEvent_ReturnsPendingBooking()
    {
        // Arrange
        const int eventId = 1;
        SetupExistingEvent(eventId);

        Booking? savedBooking = null;

        _repositoryMock
            .Setup(r => r.Add(It.IsAny<Booking>()))
            .Callback<Booking>(booking => savedBooking = booking);

        // Act
        var result = await _service.CreateBookingAsync(eventId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(eventId, result.EventId);
        Assert.Equal(BookingStatus.Pending, result.Status);
        Assert.NotEqual(Guid.Empty, result.Id);

        Assert.Same(result, savedBooking);

        _repositoryMock.Verify(
            r => r.Add(It.IsAny<Booking>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateBookingAsync_MultipleBookings_ReturnsUniqueIds()
    {
        // Arrange
        const int eventId = 1;
        const int bookingCount = 3;

        SetupExistingEvent(eventId);

        // Act
        var bookings = new List<Booking>();

        for (int i = 0; i < bookingCount; i++)
        {
            bookings.Add(
                await _service.CreateBookingAsync(eventId));
        }

        // Assert
        Assert.Equal(
            bookingCount,
            bookings.Select(b => b.Id).Distinct().Count());

        _repositoryMock.Verify(
            r => r.Add(It.IsAny<Booking>()),
            Times.Exactly(bookingCount));
    }

    [Fact]
    public async Task GetBookingByIdAsync_ExistingId_ReturnsCorrectBooking()
    {
        // Arrange
        var expectedBooking = new Booking
        {
            EventId = 1
        };

        _repositoryMock
            .Setup(r => r.GetById(expectedBooking.Id))
            .Returns(expectedBooking);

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
    public async Task ConfirmBookingAsync_ExistingBooking_ChangesStatusToConfirmed()
    {
        // Arrange
        var booking = new Booking
        {
            EventId = 1
        };

        _repositoryMock
            .Setup(r => r.GetById(booking.Id))
            .Returns(booking);

        // Act
        await _service.ConfirmBookingAsync(booking.Id);

        // Assert
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.NotNull(booking.ProcessedAt);

        _repositoryMock.Verify(
            r => r.Update(booking),
            Times.Once);
    }

    [Fact]
    public async Task RejectBookingAsync_ExistingBooking_ChangesStatusToRejected()
    {
        // Arrange
        var booking = new Booking
        {
            EventId = 1
        };

        _repositoryMock
            .Setup(r => r.GetById(booking.Id))
            .Returns(booking);

        // Act
        await _service.RejectBookingAsync(booking.Id);

        // Assert
        Assert.Equal(BookingStatus.Rejected, booking.Status);
        Assert.NotNull(booking.ProcessedAt);

        _repositoryMock.Verify(
            r => r.Update(booking),
            Times.Once);
    }

    [Fact]
    public async Task CreateBookingAsync_NonExistingEvent_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int eventId = 999;

        _eventServiceMock
            .Setup(s => s.GetById(eventId))
            .Returns((Event?)null);

        // Act
        var action = () => _service.CreateBookingAsync(eventId);

        // Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(action);

        _repositoryMock.Verify(
            r => r.Add(It.IsAny<Booking>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_DeletedEvent_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int eventId = 1;

        _eventServiceMock
            .SetupSequence(s => s.GetById(eventId))
            .Returns(new Event { Id = eventId })
            .Returns((Event?)null);

        _eventServiceMock
            .Setup(s => s.Delete(eventId))
            .Returns(true);

        // Сначала убеждаемся, что событие существует.
        Assert.NotNull(_eventServiceMock.Object.GetById(eventId));

        // Удаляем событие.
        var deleted = _eventServiceMock.Object.Delete(eventId);

        Assert.True(deleted);

        // Act
        var action = () => _service.CreateBookingAsync(eventId);

        // Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(action);

        _repositoryMock.Verify(
            r => r.Add(It.IsAny<Booking>()),
            Times.Never);
    }

    [Fact]
    public async Task GetBookingByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        var bookingId = Guid.NewGuid();

        _repositoryMock
            .Setup(r => r.GetById(bookingId))
            .Returns((Booking?)null);

        // Act
        var result = await _service.GetBookingByIdAsync(bookingId);

        // Assert
        Assert.Null(result);
    }
}
