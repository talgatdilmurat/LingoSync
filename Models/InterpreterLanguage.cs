namespace LingoSync.Models;

public class InterpreterLanguage
{
    public int InterpreterId { get; set; }
    public Interpreter? Interpreter { get; set; }

    public int LanguageId { get; set; }
    public Language? Language { get; set; }

    public bool IsPrimary { get; set; }
    public string? ProficiencyLevel { get; set; } // Fluent, Advanced, Intermediate
}
