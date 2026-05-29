using LingoSync.Data;
using LingoSync.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LingoSync.Controllers;

public class InterpretersController : Controller
{
    private readonly ApplicationDbContext _db;

    public InterpretersController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, int? languageId, InterpreterStatus? status)
    {
        var query = _db.Interpreters
            .Include(i => i.PrimaryLanguage)
            .Include(i => i.AdditionalLanguages).ThenInclude(il => il.Language)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(i => i.FirstName.Contains(search) || i.LastName.Contains(search) || i.Email!.Contains(search));

        if (languageId.HasValue)
            query = query.Where(i => i.PrimaryLanguageId == languageId
                                  || i.AdditionalLanguages.Any(il => il.LanguageId == languageId));

        if (status.HasValue)
            query = query.Where(i => i.Status == status);

        ViewBag.Languages = new SelectList(await _db.Languages.Where(l => l.IsActive).OrderBy(l => l.Name).ToListAsync(), "Id", "Name");
        ViewBag.Search = search;
        ViewBag.LanguageFilter = languageId;
        ViewBag.StatusFilter = status;

        return View(await query.OrderBy(i => i.LastName).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var interpreter = await _db.Interpreters
            .Include(i => i.PrimaryLanguage)
            .Include(i => i.AdditionalLanguages).ThenInclude(il => il.Language)
            .Include(i => i.Appointments).ThenInclude(a => a.Language)
            .Include(i => i.AvailabilitySlots)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (interpreter == null) return NotFound();
        return View(interpreter);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Languages = new SelectList(await _db.Languages.Where(l => l.IsActive).OrderBy(l => l.Name).ToListAsync(), "Id", "Name");
        return View(new Interpreter());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Interpreter interpreter)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Languages = new SelectList(await _db.Languages.Where(l => l.IsActive).OrderBy(l => l.Name).ToListAsync(), "Id", "Name");
            return View(interpreter);
        }

        interpreter.CreatedAt = DateTime.UtcNow;
        _db.Interpreters.Add(interpreter);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{interpreter.FullName} added successfully.";
        return RedirectToAction(nameof(Details), new { id = interpreter.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var interpreter = await _db.Interpreters.FindAsync(id);
        if (interpreter == null) return NotFound();

        ViewBag.Languages = new SelectList(await _db.Languages.Where(l => l.IsActive).OrderBy(l => l.Name).ToListAsync(), "Id", "Name");
        return View(interpreter);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Interpreter model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Languages = new SelectList(await _db.Languages.Where(l => l.IsActive).OrderBy(l => l.Name).ToListAsync(), "Id", "Name");
            return View(model);
        }

        var interpreter = await _db.Interpreters.FindAsync(id);
        if (interpreter == null) return NotFound();

        interpreter.FirstName = model.FirstName;
        interpreter.LastName = model.LastName;
        interpreter.Email = model.Email;
        interpreter.Phone = model.Phone;
        interpreter.PrimaryLanguageId = model.PrimaryLanguageId;
        interpreter.Status = model.Status;
        interpreter.Notes = model.Notes;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Interpreter updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var interpreter = await _db.Interpreters.FindAsync(id);
        if (interpreter == null) return NotFound();

        _db.Interpreters.Remove(interpreter);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Interpreter removed.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAvailability(int interpreterId, DateTime startTime, DateTime endTime, string? notes)
    {
        _db.AvailabilitySlots.Add(new AvailabilitySlot
        {
            InterpreterId = interpreterId,
            StartTime = startTime.ToUniversalTime(),
            EndTime = endTime.ToUniversalTime(),
            Notes = notes
        });

        await _db.SaveChangesAsync();
        TempData["Success"] = "Availability slot added.";
        return RedirectToAction(nameof(Details), new { id = interpreterId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAvailability(int slotId, int interpreterId)
    {
        var slot = await _db.AvailabilitySlots.FindAsync(slotId);
        if (slot != null)
        {
            _db.AvailabilitySlots.Remove(slot);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id = interpreterId });
    }
}
