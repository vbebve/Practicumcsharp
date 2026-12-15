
using Practicum.Interfaces;
using Practicum.Models;

namespace Practicum.Realizations;

public class BookingBackgroundService : BackgroundService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IEventRepository _eventRepository;
    private readonly ILogger<BookingBackgroundService> _logger;

    private readonly SemaphoreSlim _processingSemaphore = new(1, 1);

    public BookingBackgroundService(
        IBookingRepository bookingRepository,
        IEventRepository eventRepository,
        ILogger<BookingBackgroundService> logger)
    {
        _bookingRepository = bookingRepository;
        _eventRepository = eventRepository;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "BookingBackgroundService запущен");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var pendingBookings =
                    _bookingRepository.GetPendingBookings().ToList();

                var tasks = pendingBookings.Select(
                    booking => ProcessBookingAsync(booking, stoppingToken));

                await Task.WhenAll(tasks);

                await Task.Delay(
                    TimeSpan.FromSeconds(1),
                    stoppingToken);
            }
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            // Штатное завершение фонового сервиса
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ошибка при обработке бронирований");
        }

        _logger.LogInformation(
            "BookingBackgroundService остановлен");
    }

    private async Task ProcessBookingAsync(
        Booking booking,
        CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation(
                "Начата обработка бронирования {BookingId}",
                booking.Id);

            // Имитация внешнего вызова.
            // Выполняется до захвата семафора.
            await Task.Delay(
                TimeSpan.FromSeconds(2),
                stoppingToken);

            await _processingSemaphore.WaitAsync(stoppingToken);

            try
            {
                var eventItem =
                    _eventRepository.GetEvent(booking.EventId);

                // Событие было удалено
                if (eventItem == null)
                {
                    booking.Reject();

                    _bookingRepository.Update(booking);

                    _logger.LogWarning(
                        "Бронирование {BookingId} отклонено: событие {EventId} не найдено",
                        booking.Id,
                        booking.EventId);

                    return;
                }

                // Событие существует — подтверждаем бронь
                booking.Confirm();

                _bookingRepository.Update(booking);

                _logger.LogInformation(
                    "Бронирование {BookingId} подтверждено",
                    booking.Id);
            }
            finally
            {
                _processingSemaphore.Release();
            }
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Обработка бронирования {BookingId} отменена",
                booking.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ошибка при обработке бронирования {BookingId}",
                booking.Id);

            await RejectBookingAfterErrorAsync(booking);
        }
    }

    private async Task RejectBookingAfterErrorAsync(Booking booking)
    {
        await _processingSemaphore.WaitAsync();

        try
        {
            var eventItem =
                _eventRepository.GetEvent(booking.EventId);

            if (eventItem != null)
            {
                // Возвращаем зарезервированное место
                eventItem.ReleaseSeats();

                _eventRepository.TryUpdate(eventItem);
            }
            else
            {
                _logger.LogWarning(
                    "Не удалось вернуть место: событие {EventId} уже удалено",
                    booking.EventId);
            }

            booking.Reject();

            _bookingRepository.Update(booking);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "Не удалось отклонить бронирование {BookingId} и восстановить состояние хранилищ",
                booking.Id);
        }
        finally
        {
            _processingSemaphore.Release();
        }
    }
}
