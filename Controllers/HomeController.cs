using System.Diagnostics;
using LingoSync.Data;
using LingoSync.Models;
using LingoSync.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LingoSync.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;

        var vm = new DashboardViewModel
        {
            TotalAppointments = await _db.Appointments.CountAsync(),
            PendingAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Pending),
            ConfirmedAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Confirmed),
            CompletedAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Completed),
            CancelledAppointments = await _db.Appointments.CountAsync(a => a.Status == AppointmentStatus.Cancelled),
            TotalInterpreters = await _db.Interpreters.CountAsync(),
            ActiveInterpreters = await _db.Interpreters.CountAsync(i => i.Status == InterpreterStatus.Active),
            TotalLanguages = await _db.Languages.CountAsync(l => l.IsActive),

            UpcomingAppointments = await _db.Appointments
                .Include(a => a.Language)
                .Include(a => a.Interpreter)
                .Where(a => a.StartTime >= now && a.Status != AppointmentStatus.Cancelled)
                .OrderBy(a => a.StartTime)
                .Take(5)
                .ToListAsync(),

            RecentAppointments = await _db.Appointments
                .Include(a => a.Language)
                .Include(a => a.Interpreter)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToListAsync(),

            AppointmentsByLanguage = await _db.Appointments
                .Include(a => a.Language)
                .GroupBy(a => a.Language!.Name)
                .Select(g => new { Language = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Language, x => x.Count),

            AppointmentsByType = (await _db.Appointments
                .Select(a => a.Type)
                .ToListAsync())
                .GroupBy(t => t.ToString())
                .ToDictionary(g => g.Key, g => g.Count())
        };

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [Route("/Home/StatusCode")]
    public IActionResult StatusCode(int? code)
    {
        ViewBag.StatusCode = code ?? 404;
        Response.StatusCode = code ?? 404;
        return View("StatusCode");
    }
}
