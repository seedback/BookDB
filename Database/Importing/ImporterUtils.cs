using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BookDB.Database.Importing;

public static partial class ImporterUtils
{
  public static int? GetYearOrNullFromString(string? input)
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

  public static string? GetDateOrNullFromString(string? input)
  {
    if (input == null) return null;
    if (input.Length < 10)
    {
      throw new FormatException(
          $"Expected '{input}' to start with a date in the format 'YYYY-MM-DD', but it is too short.");
    }

    string dateString = input[..10];
    if (!DateRegex().IsMatch(dateString))
    {
      throw new FormatException(
          $"Expected the first ten characters of '{input}' to be in the format 'YYYY-MM-DD', but got '{dateString}'.");
    }

    return dateString;
  }

  [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$")]
  private static partial Regex DateRegex();
}