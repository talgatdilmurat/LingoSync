using LingoSync.Models;
using Microsoft.EntityFrameworkCore;

namespace LingoSync.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Language> Languages { get; set; }
    public DbSet<Interpreter> Interpreters { get; set; }
    public DbSet<InterpreterLanguage> InterpreterLanguages { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<AvailabilitySlot> AvailabilitySlots { get; set; }
    public DbSet<AppointmentNote> AppointmentNotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InterpreterLanguage>()
            .HasKey(il => new { il.InterpreterId, il.LanguageId });

        modelBuilder.Entity<InterpreterLanguage>()
            .HasOne(il => il.Interpreter)
            .WithMany(i => i.AdditionalLanguages)
            .HasForeignKey(il => il.InterpreterId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<InterpreterLanguage>()
            .HasOne(il => il.Language)
            .WithMany()
            .HasForeignKey(il => il.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Interpreter)
            .WithMany(i => i.Appointments)
            .HasForeignKey(a => a.InterpreterId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Language)
            .WithMany(l => l.Appointments)
            .HasForeignKey(a => a.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Interpreter>()
            .HasOne(i => i.PrimaryLanguage)
            .WithMany(l => l.Interpreters)
            .HasForeignKey(i => i.PrimaryLanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Language>().HasData(
            new Language { Id = 1, Name = "Spanish", Code = "es", IsActive = true },
            new Language { Id = 2, Name = "French", Code = "fr", IsActive = true },
            new Language { Id = 3, Name = "Mandarin Chinese", Code = "zh", IsActive = true },
            new Language { Id = 4, Name = "Arabic", Code = "ar", IsActive = true },
            new Language { Id = 5, Name = "Russian", Code = "ru", IsActive = true },
            new Language { Id = 6, Name = "Kazakh", Code = "kk", IsActive = true },
            new Language { Id = 7, Name = "Portuguese", Code = "pt", IsActive = true },
            new Language { Id = 8, Name = "German", Code = "de", IsActive = true }
        );

        modelBuilder.Entity<Interpreter>().HasData(
            new Interpreter
            {
                Id = 1, FirstName = "Maria", LastName = "Garcia",
                Email = "m.garcia@example.com", Phone = "555-0101",
                PrimaryLanguageId = 1, Status = InterpreterStatus.Active,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Interpreter
            {
                Id = 2, FirstName = "Jean", LastName = "Dupont",
                Email = "j.dupont@example.com", Phone = "555-0102",
                PrimaryLanguageId = 2, Status = InterpreterStatus.Active,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Interpreter
            {
                Id = 3, FirstName = "Wei", LastName = "Chen",
                Email = "w.chen@example.com", Phone = "555-0103",
                PrimaryLanguageId = 3, Status = InterpreterStatus.Active,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Interpreter
            {
                Id = 4, FirstName = "Aisha", LastName = "Al-Rashid",
                Email = "a.rashid@example.com", Phone = "555-0104",
                PrimaryLanguageId = 4, Status = InterpreterStatus.Active,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
