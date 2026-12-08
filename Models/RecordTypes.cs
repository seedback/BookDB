namespace BookDB.Models;

public record BookRecord(
    long RecordId,
    string Title,
    string? Authors,
    string? LanguageOriginal,
    string? LanguagePrinted,
    int? YearWritten,
    int? YearPrinted);

public record AuthorRecord(long RecordId, string? Name, string? ParentName);

public record SeriesRecord(long RecordId, string Title, string? ParentTitle);

public record GenreRecord(long RecordId, string Name, string? ParentName);
