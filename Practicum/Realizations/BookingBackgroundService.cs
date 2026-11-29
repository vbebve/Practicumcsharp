using Practicum.Interfaces;

namespace Practicum.Realizations
{
    public class BookingBackgroundService : BackgroundService
    {
        private readonly IBookingRepository _repository;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BookingBackgroundService> _logger;

        public BookingBackgroundService(
            IBookingRepository repository,
            IServiceScopeFactory scopeFactory,
            ILogger<BookingBackgroundService> logger)
        {
            _repository = repository;
            _scopeFactory = scopeFactory;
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
                        _repository.GetPendingBookings();

                    foreach (var booking in pendingBookings)
                    {
                        stoppingToken.ThrowIfCancellationRequested();

                        _logger.LogInformation(
                            "Начата обработка бронирования {BookingId}",
                            booking.Id);

                        // Имитация обращения к внешней системе
                        await Task.Delay(
                            TimeSpan.FromSeconds(2),
                            stoppingToken);

                        // Получаем BookingService в отдельном DI scope
                        using var scope = _scopeFactory.CreateScope();

                        var bookingService = scope.ServiceProvider
                            .GetRequiredService<IBookingService>();

                        await bookingService.ConfirmBookingAsync(booking.Id);

                        _logger.LogInformation(
                            "Бронирование {BookingId} подтверждено",
                            booking.Id);
                    }

                    // Пауза между проверками хранилища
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
    }
}