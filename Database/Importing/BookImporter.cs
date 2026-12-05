using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using BookDB.Database.Repositories;
using BookDB.Models;

namespace BookDB.Database.Importing;

public static partial class BookImporter
{
  public static void ImportBookTable(
      string? filePath)
  {
    List<XElement> bookTable = AccessXmlReader.ReadTable(filePath, "Book");

    Debug.Print($"Importing Book table with {bookTable.Count.ToString()} rows.");

    foreach (XElement bookElement in bookTable)
    {
      string? title = bookElement.Element("title")?.Value;
      string? originalTitle = bookElement.Element("original_title")?.Value;
      string? yearWritten = bookElement.Element("year_written")?.Value;
      string? yearTranslated = bookElement.Element("year_translated")?.Value;
      string? yearPrinted = bookElement.Element("year_printed")?.Value;
      string? isbn = bookElement.Element("isbn")?.Value;
      string? dateRegistered = bookElement.Element("date_registered")?.Value;

      Book book = new();
      if (title == null)
      {
        Debug.Print(
            $"Missing title on imported book ID {bookElement.Element("id")?.Value}");
        continue;
      }

      book.Title = title;
      book.OriginalTitle = originalTitle;
      book.YearWritten = GetYearOrNullFromString(yearWritten);
      book.YearTranslated = GetYearOrNullFromString(yearTranslated);
      book.YearPrinted = GetYearOrNullFromString(yearPrinted);
      book.Isbn = isbn;
      book.DateRegistered = GetDateOrNullFromString(dateRegistered);

      BookRepository.Insert(book);
    }
    Debug.Print("Books imported");
  }

  private static int? GetYearOrNullFromString(string? input)
  {
    if (input == null) return null;
    string yearString = input[..4];
    if (!yearString.All(char.IsDigit))
    {
      throw new FormatException(
          $"Expected the first four characters of '{input}' to be numeric, but got '{yearString}'.");
    }

    return int.Parse(yearString);
  }

  private static string? GetDateOrNullFromString(string? input)
  {
    if (input == null) return null;
    if (input.Length < 10)
    {
      throw new FormatException(
          $"Expected '{input}' to start with a date in the format 'YYYY-MM-DD', but it is too short.");
    }

    string dateString = input[..10];
    if (!MyRegex().IsMatch(dateString))
    {
      throw new FormatException(
          $"Expected the first ten characters of '{input}' to be in the format 'YYYY-MM-DD', but got '{dateString}'.");
    }

    return dateString;
  }

  [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$")]
  private static partial Regex MyRegex();
}