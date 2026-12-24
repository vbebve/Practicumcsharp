using Practicum.Interfaces;
using Practicum.Realizations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Хранилище событий
builder.Services.AddSingleton<
    IEventRepository,
    InMemoryEventRepository>();

// Хранилище бронирований
builder.Services.AddSingleton<
    IBookingRepository,
    InMemoryBookingRepository>();

// Сервис бронирований
builder.Services.AddScoped<
    IBookingService,
    BookingService>();

// Фоновый сервис
builder.Services.AddHostedService<
    BookingBackgroundService>();

// Регистрация сервиса
builder.Services.AddSingleton<IEventService, EventService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
