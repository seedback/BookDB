using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Linq;
using BookDB.Database.Repositories;
using BookDB.Models;

namespace BookDB.Database.Importing;

public static class BooksAuthorsImporter
{
  public static void ImportBooksAuthorsTable(
      string? filePath,
      Dictionary<XmlId, BookId> bookIdMap,
      Dictionary<XmlId, AuthorId> authorIdMap)
  {
    List<XElement> booksAuthorsTable =
        AccessXmlReader.ReadTable(filePath, "BookToAuthor");

    foreach (XElement bookElement in booksAuthorsTable)
    {
      BookAuthor bookAuthor = new();

      string? bookId = bookElement.Element("book_id")?.Value;
      string? authorId = bookElement.Element("author_id")?.Value;
      string? dateRegistered = bookElement.Element("date_registered")?.Value;

      Debug.Assert(bookId != null, nameof(bookId) + " != null");
      bookAuthor.BookId = bookIdMap[new XmlId(long.Parse(bookId))];
      Debug.Assert(authorId != null, nameof(authorId) + " != null");
      bookAuthor.AuthorId = authorIdMap[new XmlId(long.Parse(authorId))];
      bookAuthor.AuthorOrder = 0;
      bookAuthor.DateRegistered =
          ImporterUtils.GetDateOrNullFromString(dateRegistered);

      BooksAuthorRepository.Insert(bookAuthor);
    }
  }
}