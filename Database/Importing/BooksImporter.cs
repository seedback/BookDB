using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Linq;
using BookDB.Database.Repositories;
using BookDB.Models;

namespace BookDB.Database.Importing;

public static class BooksImporter
{
  public static Dictionary<long, long> ImportBooksTable(string? filePath)
  {
    List<XElement> bookTable = AccessXmlReader.ReadTable(filePath, "Book");
    List<Book> idlessBooks = new();
    Dictionary<long, long> idMap = [];

    foreach (XElement bookElement in bookTable)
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
      
      if (title == null)
      {
        Debug.Print(
            $"Missing title on imported book ID {
              bookElement.Element("id")?.Value
            }");
        continue;
      }

      book.Id = long.Parse(id);
      book.Title = title;
      book.OriginalTitle = originalTitle;
      book.YearWritten = ImporterUtils.GetYearOrNullFromString(yearWritten);
      book.YearTranslated = ImporterUtils.GetYearOrNullFromString(yearTranslated);
      book.YearPrinted = ImporterUtils.GetYearOrNullFromString(yearPrinted);
      book.Isbn = isbn;
      book.DateRegistered = ImporterUtils.GetDateOrNullFromString(dateRegistered);

      if (book.Id == -1)
      {
        idlessBooks.Add(book);
        continue;
      }
      long newId = BookRepository.Insert(book);
      Debug.Assert(book.Id != null, "Book is missing ID.");
      idMap.Add((long)book.Id, newId);
    }

    foreach (Book book in idlessBooks)
    {
      BookRepository.Insert(book);
      Debug.Print($"WARNING: Book with title {book.Title} did not have an original ID. "
                  + "The book will be added to the end of the table, but any relationships WILL fail.");
    }
    return idMap;
  }
}