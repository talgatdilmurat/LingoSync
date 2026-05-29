using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LingoSync.Models.ViewModels;

public class AppointmentCreateViewModel
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; } = DateTime.Now.AddHours(1);

    [Required]
    public DateTime EndTime { get; set; } = DateTime.Now.AddHours(2);

    [Required, StringLength(300)]
    public string Location { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string ClientName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ClientPhone { get; set; }

    [StringLength(200), EmailAddress]
    public string? ClientEmail { get; set; }

    [Required]
    public int LanguageId { get; set; }

    public int? InterpreterId { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public AppointmentType Type { get; set; } = AppointmentType.Other;

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsRemote { get; set; }
    public string? MeetingLink { get; set; }

    public SelectList? Languages { get; set; }
    public SelectList? Interpreters { get; set; }
}

public class AppointmentIndexViewModel
{
    public IEnumerable<Appointment> Appointments { get; set; } = new List<Appointment>();
    public string? SearchTerm { get; set; }
    public int? LanguageFilter { get; set; }
    public AppointmentStatus? StatusFilter { get; set; }
    public SelectList? Languages { get; set; }
}

public class CalendarViewModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public IEnumerable<Appointment> Appointments { get; set; } = new List<Appointment>();
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
}
