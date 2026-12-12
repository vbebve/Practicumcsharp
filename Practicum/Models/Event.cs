using Microsoft.AspNetCore.Http.Connections;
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

    public bool TryReserveSeats(int count = 1)
    {
        if (AvailableSeats >= count)
        {
            AvailableSeats -= count;
            return true;
        }
        return false;
    }
    public void ReleaseSeats(int count = 1)
    {
        AvailableSeats += count;
    }
}