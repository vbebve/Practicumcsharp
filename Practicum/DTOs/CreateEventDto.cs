using System.ComponentModel.DataAnnotations;

namespace Practicum.DTOs;

public class CreateEventDto : IValidatableObject
{
    [Required(ErrorMessage = "Название мероприятия обязательно")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required (ErrorMessage = "Количество посадочных мест обязательно")]
    public int? TotalSeats { get; set; }

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TotalSeats <= 0)
            yield return new ValidationResult(
                  "Количество мест должно быть больше нуля",
                  new[] { nameof(TotalSeats) });

        if (StartAt == default)
            yield return new ValidationResult(
                "Дата начала обязательна",
                new[] { nameof(StartAt) });

        if (EndAt == default)
            yield return new ValidationResult(
                "Дата окончания обязательна",
                new[] { nameof(EndAt) });

        if (StartAt != default && EndAt != default && EndAt <= StartAt)
            yield return new ValidationResult(
                "Дата окончания должна быть позже даты начала",
                new[] { nameof(EndAt) });
    }
}