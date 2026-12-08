using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace BookDB.Database.Importing;

public static class AccessDbImporter
{
  public static void ImportDb(
      string? booksFilePath,
      string? authorsFilePath,
      string? bookAuthorsFilePath)
  {
    Dictionary<long, long> bookIdMap = [];
    Dictionary<long, long> authorIdMap = [];

    Debug.Print("Importing book table");
    bookIdMap = BooksImporter.ImportBooksTable(booksFilePath);
    Debug.Print("Finished importing book table");


    Debug.Print("Importing author table");
    authorIdMap = AuthorsImporter.ImportAuthorsTable(authorsFilePath);
    Debug.Print("Finished importing author table");

    foreach (KeyValuePair<long, long> entry in bookIdMap)
      Console.WriteLine($"{entry.Key} -> {entry.Value}");
  }
}