using LingoSync.Data;
using LingoSync.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LingoSync.Controllers;

public class LanguagesController : Controller
{
    private readonly ApplicationDbContext _db;

    public LanguagesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var languages = await _db.Languages
            .Include(l => l.Interpreters)
            .Include(l => l.Appointments)
            .OrderBy(l => l.Name)
            .ToListAsync();

        return View(languages);
    }

    public IActionResult Create() => View(new Language());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Language language)
    {
        if (!ModelState.IsValid) return View(language);

        _db.Languages.Add(language);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Language '{language.Name}' added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var language = await _db.Languages.FindAsync(id);
        if (language == null) return NotFound();
        return View(language);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Language model)
    {
        if (!ModelState.IsValid) return View(model);

        var language = await _db.Languages.FindAsync(id);
        if (language == null) return NotFound();

        language.Name = model.Name;
        language.Code = model.Code;
        language.Notes = model.Notes;
        language.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Language updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var language = await _db.Languages.FindAsync(id);
        if (language == null) return NotFound();

        language.IsActive = !language.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Language {(language.IsActive ? "activated" : "deactivated")}.";
        return RedirectToAction(nameof(Index));
    }
}
