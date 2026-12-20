using Practicum.DTOs;
using System.ComponentModel.DataAnnotations;

namespace Practicum.Models;

public class Event : IValidatableObject
{
    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public int TotalSeats { get; private set; }

    public int AvailableSeats { get; private set; }

    public DateTime StartAt { get; private set; }

    public DateTime EndAt { get; private set; }

    private Event() { }

    public static Event Create(CreateEventDto createEventDto)
    {
        ArgumentNullException.ThrowIfNull(createEventDto);

        Validator.ValidateObject(
            createEventDto,
            new ValidationContext(createEventDto),
            validateAllProperties: true);

        var totalSeats = createEventDto.TotalSeats!.Value;

        var eventItem = new Event
        {
            Id = Guid.NewGuid(),
            Title = createEventDto.Title,
            Description = createEventDto.Description,
            TotalSeats = totalSeats,
            AvailableSeats = totalSeats,
            StartAt = createEventDto.StartAt,
            EndAt = createEventDto.EndAt
        };

        Validator.ValidateObject(eventItem, new ValidationContext(eventItem), validateAllProperties: true);

        return eventItem;
    }

    public void UpdateDetails(string title, string? description, DateTime startAt, DateTime endAt)
    {
        Title = title;
        Description = description;
        StartAt = startAt;
        EndAt = endAt;
    }

    public bool TryReserveSeats(int count = 1)
    {
        if (count > 0 && AvailableSeats >= count)
        {
            AvailableSeats -= count;
            return true;
        }

        return false;
    }

    public void ReleaseSeats(int count = 1)
    {
        if (count <= 0)
            return;

        AvailableSeats = Math.Min(
            AvailableSeats + count,
            TotalSeats);
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TotalSeats <= 0)
        {
            yield return new ValidationResult(
                "Количество мест должно быть больше нуля",
                new[] { nameof(TotalSeats) });
        }
    }
}