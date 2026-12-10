using System.Collections.Generic;
using System.Diagnostics;
using BookDB.Database.Repositories;

namespace BookDB.Database.Importing;

public static class AccessDbImporter
{
  public static void ImportDb(
      string? booksFilePath,
      string? authorsFilePath,
      string? booksAuthorsFilePath)
  {
    Dictionary<XmlId, BookId> bookIdMap;
    Dictionary<XmlId, AuthorId> authorIdMap;

    Debug.Print("Importing book table");
    bookIdMap = BooksImporter.ImportBooksTable(booksFilePath);
    Debug.Print("Finished importing book table");


    Debug.Print("Importing author table");
    authorIdMap = AuthorsImporter.ImportAuthorsTable(authorsFilePath);
    Debug.Print("Finished importing author table");

    Debug.Print("Importing book to author table");
    BooksAuthorsImporter.ImportBooksAuthorsTable(booksAuthorsFilePath,
        bookIdMap, authorIdMap);
    Debug.Print("Finished importing book to author table");
  }
}