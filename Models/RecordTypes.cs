namespace BookDB.Models;

public record Book(long RecordId, string Title, string? Authors, string? LanguageOriginal, string? LanguagePrinted, int? YearWritten, int? YearPrinted);
public record Author(long RecordId, string? Name, string? ParentName);
public record Series(long RecordId, string Title, string? ParentTitle);
public record Genre(long RecordId, string Name, string? ParentName);
