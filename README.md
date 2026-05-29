# LingoSync

**Interpreter Scheduling & Assignment System** — an ASP.NET Core MVC app that books certified
interpreters to client appointments with real-time conflict detection.

Built as part of a C# capstone trio alongside [CertPath](../CertPath) and [Vocana](../Vocana).

---

## What it does

- **Appointment lifecycle.** Pending → Confirmed → In Progress → Completed / Cancelled, with notes & history per appointment.
- **Language-matched interpreter assignment.** Only interpreters who speak the appointment language appear in the picker, primary speakers ranked first.
- **Conflict detection.** When you select an interpreter who's already booked in the same time window, a yellow warning surfaces the conflicting appointment's title and time. Detection is timezone-correct and excludes the appointment being edited.
- **Scheduling calendar.** Month grid with appointments rendered as color-coded badges, prev/next navigation, today highlight.
- **Interpreter records.** Primary + additional languages, status (Active / Inactive / OnLeave), per-interpreter availability slots, full appointment history.
- **Admin dashboard.** Status pill row, language breakdown, upcoming appointments, recent activity.

## Killer feature: live conflict detection

The interpreter dropdown is wired to `GET /Appointments/GetAvailableInterpreters` which returns each candidate as:

```json
{ "id": 1, "name": "Maria Garcia", "isPrimaryLanguage": true,
  "isAvailable": false, "conflict": { "conflictTitle": "IRB Refugee Hearing",
  "conflictStart": "2026-05-13T14:00:00Z", "conflictEnd": "2026-05-13T15:00:00Z" } }
```

Available interpreters are marked **●**, busy ones **⚠**, primary speakers get a **★**.
Selecting a busy interpreter reveals an inline alert naming the conflict. You can still save
(override), but the warning makes the trade-off explicit.

## Stack

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8 + SQL Server LocalDB
- Bootstrap 5 + a small custom design system (navy + brass-accent monogram brand mark)

## Run locally

```bash
dotnet run --project LingoSync.csproj
```

Default URL: `http://localhost:5101`. On first run, EF Core creates the `LingoSyncDb` database
on `(localdb)\mssqllocaldb` and seeds 8 languages + 4 interpreters.

To reset: drop the database, restart the app.

## Schema

```
Languages           ─┐
                     ├─ Interpreters (PrimaryLanguageId)
                     │     └─ InterpreterLanguages (additional)
                     │     └─ AvailabilitySlots
                     │
                     └─ Appointments (LanguageId, InterpreterId nullable)
                              └─ AppointmentNotes
```

`Appointment.InterpreterId` is nullable so an unassigned appointment is a first-class state,
not an error state.

## Why I built this

I'm a certified interpreter (IRB, Mandarin/Uyghur/Kazakh) and have done court, medical, 311
and 911 work. The systems that book this work tend to be either spreadsheets or oversized
LOB tools. I wanted to model the workflow honestly — language match, time window, status
lifecycle — and surface the *one* check a scheduler always needs: *is this person actually
available right now?*

## Demo

![LingoSync demo](docs/lingosync-demo.gif)

## License

MIT — see [LICENSE](LICENSE).
