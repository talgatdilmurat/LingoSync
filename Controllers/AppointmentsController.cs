using LingoSync.Data;
using LingoSync.Models;
using LingoSync.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LingoSync.Controllers;

public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AppointmentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, int? languageId, AppointmentStatus? status)
    {
        var query = _db.Appointments
            .Include(a => a.Language)
            .Include(a => a.Interpreter)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.Title.Contains(search) || a.ClientName.Contains(search) || a.Location.Contains(search));

        if (languageId.HasValue)
            query = query.Where(a => a.LanguageId == languageId);

        if (status.HasValue)
            query = query.Where(a => a.Status == status);

        var vm = new AppointmentIndexViewModel
        {
            Appointments = await query.OrderByDescending(a => a.StartTime).ToListAsync(),
            SearchTerm = search,
            LanguageFilter = languageId,
            StatusFilter = status,
            Languages = new SelectList(await _db.Languages.Where(l => l.IsActive).OrderBy(l => l.Name).ToListAsync(), "Id", "Name")
        };

        return View(vm);
    }

    public async Task<IActionResult> Calendar(int? year, int? month)
    {
        var now = DateTime.Now;
        var y = year ?? now.Year;
        var m = month ?? now.Month;

        var startOfMonth = new DateTime(y, m, 1, 0, 0, 0, DateTimeKind.Local).ToUniversalTime();
        var endOfMonth = startOfMonth.AddMonths(1);

        var appointments = await _db.Appointments
            .Include(a => a.Language)
            .Include(a => a.Interpreter)
            .Where(a => a.StartTime >= startOfMonth && a.StartTime < endOfMonth)
            .OrderBy(a => a.StartTime)
            .ToListAsync();

        return View(new CalendarViewModel { Year = y, Month = m, Appointments = appointments });
    }

    public async Task<IActionResult> Details(int id)
    {
        var appt = await _db.Appointments
            .Include(a => a.Language)
            .Include(a => a.Interpreter)
            .Include(a => a.Notes)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appt == null) return NotFound();
        return View(appt);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildCreateVm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Languages = await GetLanguageSelectList();
            vm.Interpreters = await GetInterpreterSelectList(vm.LanguageId);
            return View(vm);
        }

        var appt = new Appointment
        {
            Title = vm.Title,
            StartTime = vm.StartTime.ToUniversalTime(),
            EndTime = vm.EndTime.ToUniversalTime(),
            Location = vm.Location,
            ClientName = vm.ClientName,
            ClientPhone = vm.ClientPhone,
            ClientEmail = vm.ClientEmail,
            LanguageId = vm.LanguageId,
            InterpreterId = vm.InterpreterId,
            Status = vm.Status,
            Type = vm.Type,
            Description = vm.Description,
            IsRemote = vm.IsRemote,
            MeetingLink = vm.MeetingLink,
            CreatedAt = DateTime.UtcNow
        };

        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Appointment created successfully.";
        return RedirectToAction(nameof(Details), new { id = appt.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt == null) return NotFound();

        var vm = new AppointmentCreateViewModel
        {
            Title = appt.Title,
            StartTime = appt.StartTime.ToLocalTime(),
            EndTime = appt.EndTime.ToLocalTime(),
            Location = appt.Location,
            ClientName = appt.ClientName,
            ClientPhone = appt.ClientPhone,
            ClientEmail = appt.ClientEmail,
            LanguageId = appt.LanguageId,
            InterpreterId = appt.InterpreterId,
            Status = appt.Status,
            Type = appt.Type,
            Description = appt.Description,
            IsRemote = appt.IsRemote,
            MeetingLink = appt.MeetingLink,
            Languages = await GetLanguageSelectList(),
            Interpreters = await GetInterpreterSelectList(appt.LanguageId)
        };

        ViewBag.AppointmentId = id;
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AppointmentCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Languages = await GetLanguageSelectList();
            vm.Interpreters = await GetInterpreterSelectList(vm.LanguageId);
            ViewBag.AppointmentId = id;
            return View(vm);
        }

        var appt = await _db.Appointments.FindAsync(id);
        if (appt == null) return NotFound();

        appt.Title = vm.Title;
        appt.StartTime = vm.StartTime.ToUniversalTime();
        appt.EndTime = vm.EndTime.ToUniversalTime();
        appt.Location = vm.Location;
        appt.ClientName = vm.ClientName;
        appt.ClientPhone = vm.ClientPhone;
        appt.ClientEmail = vm.ClientEmail;
        appt.LanguageId = vm.LanguageId;
        appt.InterpreterId = vm.InterpreterId;
        appt.Status = vm.Status;
        appt.Type = vm.Type;
        appt.Description = vm.Description;
        appt.IsRemote = vm.IsRemote;
        appt.MeetingLink = vm.MeetingLink;
        appt.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Appointment updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt == null) return NotFound();

        appt.Status = status;
        appt.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Status updated to {status}.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(int id, string content, bool isInternal)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            TempData["Error"] = "Note content cannot be empty.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _db.AppointmentNotes.Add(new AppointmentNote
        {
            AppointmentId = id,
            Content = content,
            IsInternal = isInternal,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "Admin"
        });

        await _db.SaveChangesAsync();
        TempData["Success"] = "Note added.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt == null) return NotFound();

        _db.Appointments.Remove(appt);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Appointment deleted.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<JsonResult> GetAvailableInterpreters(int languageId, DateTime start, DateTime end, int? excludeAppointmentId = null)
    {
        var startUtc = start.ToUniversalTime();
        var endUtc = end.ToUniversalTime();

        // Find conflicts: every interpreter who is double-booked in this window
        var conflictsQuery = _db.Appointments
            .Where(a => a.InterpreterId.HasValue
                     && a.Status != AppointmentStatus.Cancelled
                     && a.StartTime < endUtc
                     && a.EndTime > startUtc);
        if (excludeAppointmentId.HasValue)
            conflictsQuery = conflictsQuery.Where(a => a.Id != excludeAppointmentId.Value);

        var conflicts = await conflictsQuery
            .Select(a => new { InterpreterId = a.InterpreterId!.Value, ConflictTitle = a.Title, ConflictStart = a.StartTime, ConflictEnd = a.EndTime })
            .ToListAsync();

        var busyIds = conflicts.Select(c => c.InterpreterId).Distinct().ToHashSet();

        var languageMatched = await _db.Interpreters
            .Include(i => i.AdditionalLanguages)
            .Where(i => i.Status == InterpreterStatus.Active
                     && (i.PrimaryLanguageId == languageId
                         || i.AdditionalLanguages.Any(il => il.LanguageId == languageId)))
            .Select(i => new { i.Id, Name = i.FirstName + " " + i.LastName, IsPrimary = i.PrimaryLanguageId == languageId })
            .ToListAsync();

        var result = languageMatched.Select(i => new
        {
            i.Id,
            i.Name,
            IsPrimaryLanguage = i.IsPrimary,
            IsAvailable = !busyIds.Contains(i.Id),
            Conflict = conflicts.FirstOrDefault(c => c.InterpreterId == i.Id)
        }).ToList();

        return Json(result);
    }

    private async Task<AppointmentCreateViewModel> BuildCreateVm()
    {
        return new AppointmentCreateViewModel
        {
            Languages = await GetLanguageSelectList(),
            Interpreters = new SelectList(Enumerable.Empty<object>(), "Id", "Name")
        };
    }

    private async Task<SelectList> GetLanguageSelectList()
    {
        var langs = await _db.Languages.Where(l => l.IsActive).OrderBy(l => l.Name).ToListAsync();
        return new SelectList(langs, "Id", "Name");
    }

    private async Task<SelectList> GetInterpreterSelectList(int languageId)
    {
        var interps = await _db.Interpreters
            .Include(i => i.AdditionalLanguages)
            .Where(i => i.Status == InterpreterStatus.Active
                     && (i.PrimaryLanguageId == languageId
                         || i.AdditionalLanguages.Any(il => il.LanguageId == languageId)))
            .OrderBy(i => i.LastName)
            .Select(i => new { i.Id, Name = i.FirstName + " " + i.LastName })
            .ToListAsync();
        return new SelectList(interps, "Id", "Name");
    }
}
