using Microsoft.AspNetCore.Http.Connections;
using Practicum.DTOs;
using System.ComponentModel.DataAnnotations;

namespace Practicum.Models;

public class Event
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public int TotalSeats { get; set;  }
    public int AvailableSeats { get; set; }

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    public static Event Create(CreateEventDto createEventDto)
    {
        return new Event
        {
            Id = Guid.NewGuid(),
            Title = createEventDto.Title,
            Description = createEventDto.Description,
            TotalSeats = createEventDto?.TotalSeats ?? 0,
            AvailableSeats = createEventDto?.TotalSeats ?? 0,
            StartAt = createEventDto.StartAt,
            EndAt = createEventDto.EndAt
        };
    }

    public bool TryReserveSeats(int count = 1)
    {
        if (AvailableSeats >= count && count > 0)
        {
            AvailableSeats -= count;
            return true;
        }
        return false;
    }
    public void ReleaseSeats(int count = 1)
    {
        AvailableSeats += count;
        AvailableSeats = Math.Min(AvailableSeats, TotalSeats);
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TotalSeats <= 0)
            yield return new ValidationResult(
                "Количество мест должно быть больше нуля",
                  new[] { nameof(TotalSeats) });
    }
}