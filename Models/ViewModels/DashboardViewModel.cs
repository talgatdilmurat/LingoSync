namespace LingoSync.Models.ViewModels;

public class DashboardViewModel
{
    public int TotalAppointments { get; set; }
    public int PendingAppointments { get; set; }
    public int ConfirmedAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public int CancelledAppointments { get; set; }
    public int TotalInterpreters { get; set; }
    public int ActiveInterpreters { get; set; }
    public int TotalLanguages { get; set; }
    public IEnumerable<Appointment> UpcomingAppointments { get; set; } = new List<Appointment>();
    public IEnumerable<Appointment> RecentAppointments { get; set; } = new List<Appointment>();
    public Dictionary<string, int> AppointmentsByLanguage { get; set; } = new();
    public Dictionary<string, int> AppointmentsByType { get; set; } = new();
}
