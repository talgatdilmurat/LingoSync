using System.ComponentModel.DataAnnotations;

namespace LingoSync.Models;

public enum AppointmentStatus
{
    Pending,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    NoShow
}

public enum AppointmentType
{
    Medical,
    Legal,
    Educational,
    Government,
    Business,
    Other
}

public class Appointment
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [Required, StringLength(300)]
    public string Location { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string ClientName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ClientPhone { get; set; }

    [StringLength(200)]
    public string? ClientEmail { get; set; }

    public int LanguageId { get; set; }
    public Language? Language { get; set; }

    public int? InterpreterId { get; set; }
    public Interpreter? Interpreter { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public AppointmentType Type { get; set; } = AppointmentType.Other;

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public bool IsRemote { get; set; }
    public string? MeetingLink { get; set; }

    public ICollection<AppointmentNote> Notes { get; set; } = new List<AppointmentNote>();

    public TimeSpan Duration => EndTime - StartTime;
}
