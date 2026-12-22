using System.Collections.Generic;
using System.Xml.Linq;
using BookDB.Database.Repositories;
using BookDB.Models;

namespace BookDB.Database.Importing;

public readonly record struct XmlId(long Value);

public static class BooksImporter
{
  public static Dictionary<XmlId, BookId> ImportBooksTable(string? filePath)
  {
    List<XElement> booksTable = AccessXmlReader.ReadTable(filePath, "Book");
    List<Book> idLessBooks = [];
    Dictionary<XmlId, BookId> idMap = [];

    foreach (XElement bookElement in booksTable)
    {
      Book book = new();

      string id = bookElement.Element("id")?.Value ?? "-1";
      string? title = bookElement.Element("title")?.Value;
      string? originalTitle = bookElement.Element("original_title")?.Value;
      string? yearWritten = bookElement.Element("year_written")?.Value;
      string? yearTranslated = bookElement.Element("year_translated")?.Value;
      string? yearPrinted = bookElement.Element("year_printed")?.Value;
      string? isbn = bookElement.Element("isbn")?.Value;
      string? dateRegistered = bookElement.Element("date_registered")?.Value;

      if (!ImporterUtils.HasAnyValue([title], "title", "book", id)) continue;

      XmlId originalId = new(long.Parse(id));
      book.Id = originalId.Value;
      book.Title = title;
      book.OriginalTitle = originalTitle;
      book.YearWritten = ImporterUtils.GetYearOrNullFromString(yearWritten);
      book.YearTranslated =
          ImporterUtils.GetYearOrNullFromString(yearTranslated);
      book.YearPrinted = ImporterUtils.GetYearOrNullFromString(yearPrinted);
      book.Isbn = isbn;
      book.DateRegistered =
          ImporterUtils.GetDateOrNullFromString(dateRegistered);

      ImporterUtils.InsertRecord(book, idLessBooks, idMap,
          BooksRepository.Insert);
    }

    ImporterUtils.InsertIdLessRecords(
        idLessBooks, BooksRepository.Insert,
        book => $"Book with title {book.Title}");

    return idMap;
  }
}