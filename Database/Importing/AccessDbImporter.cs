namespace BookDB.Database.Importing;

public static class AccessDbImporter
{
  public static void ImportDb(
      string? booksFilePath,
      string? authorsFilePath,
      string? bookAuthorsFilePath)
  {
    BookImporter.ImportBookTable(booksFilePath);
  }
}