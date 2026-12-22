using System;

namespace BookDB.Models;

public record struct BookRecord(
    long? Id,
    string? Title,
    string? Authors,
    string? LanguageOriginal,
    string? LanguagePrinted,
    int? YearWritten,
    int? YearPrinted)
{
  public BookRecord() : this(null, null, null, null, null, null, null)
  {
  }

  public static explicit operator BookRecord(Book book)
  {
    ArgumentNullException.ThrowIfNull(book);

    return new BookRecord(
        book.Id,
        book.Title,
        null,
        null,
        null,
        book.YearWritten,
        book.YearPrinted);
  }
}

public record AuthorRecord(long Id, string? Name, string? ParentName);

public record SeriesRecord(long Id, string Title, string? ParentTitle);

public record GenreRecord(long Id, string Name, string? ParentName);
