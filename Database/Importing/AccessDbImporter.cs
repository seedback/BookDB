using System.Diagnostics;

namespace BookDB.Database.Importing;

public static class AccessDbImporter
{
  public static void ImportDb(
      string? booksFilePath,
      string? authorsFilePath,
      string? bookAuthorsFilePath)
  {
    Debug.Print("Importing book table");
    BooksImporter.ImportBooksTable(booksFilePath);
    Debug.Print("Finished importing book table");
    Debug.Print("Importing author table");
    AuthorsImporter.ImportAuthorsTable(authorsFilePath);
    Debug.Print("Finished importing author table");
  }
}