using System.ComponentModel.DataAnnotations;

namespace LingoSync.Models;

public class AvailabilitySlot
{
    public int Id { get; set; }

    public int InterpreterId { get; set; }
    public Interpreter? Interpreter { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    public bool IsRecurring { get; set; }
    public DayOfWeek? RecurringDay { get; set; }

    public bool IsBooked { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}
