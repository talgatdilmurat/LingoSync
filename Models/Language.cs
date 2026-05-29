using System.ComponentModel.DataAnnotations;

namespace LingoSync.Models;

public class Language
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(10)]
    public string Code { get; set; } = string.Empty; // ISO 639-1 code e.g. "es", "fr"

    [StringLength(500)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Interpreter> Interpreters { get; set; } = new List<Interpreter>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
