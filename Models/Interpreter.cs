using System.ComponentModel.DataAnnotations;

namespace LingoSync.Models;

public enum InterpreterStatus
{
    Active,
    Inactive,
    OnLeave
}

public class Interpreter
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [EmailAddress, StringLength(200)]
    public string? Email { get; set; }

    [Phone, StringLength(20)]
    public string? Phone { get; set; }

    public int PrimaryLanguageId { get; set; }
    public Language? PrimaryLanguage { get; set; }

    public InterpreterStatus Status { get; set; } = InterpreterStatus.Active;

    [StringLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; } = new List<AvailabilitySlot>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<InterpreterLanguage> AdditionalLanguages { get; set; } = new List<InterpreterLanguage>();

    public string FullName => $"{FirstName} {LastName}";
}
