using System.ComponentModel.DataAnnotations;

namespace LingoSync.Models;

public class AppointmentNote
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    [Required, StringLength(2000)]
    public string Content { get; set; } = string.Empty;

    [StringLength(100)]
    public string CreatedBy { get; set; } = "Admin";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsInternal { get; set; } // admin-only notes
}
