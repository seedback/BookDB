using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using BookDB.Models;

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

  public static bool HasAnyValue(List<string?> values,
                                 string fieldName,
                                 string tableName,
                                 string? id)
  {
    if (values.Any(value => value != null)) return true;
    Debug.Print(
        $"Missing {fieldName} on imported {tableName} ID {id}");
    return false;
  }

  public static void InsertRecord<T, TId>(
      T record,
      List<T> idlessRecords,
      Dictionary<XmlId, TId> idMap,
      Func<T, TId> insertCallback)
      where T : RecordBaseWithId
  {
    Debug.Assert(record.Id != null, nameof(record.Id) + " != null");
    XmlId xmlId = new((long)record.Id);
    //           throw new InvalidOperationException("Record is missing ID.");
    if (xmlId.Value == -1)
    {
      idlessRecords.Add(record);
      return;
    }

    TId newId = insertCallback(record);
    idMap.Add(xmlId, newId);
  }

  public static void InsertIdLessRecords<T, TId>(
      List<T> idlessRecords,
      Func<T, TId> insertCallback,
      Func<T, string> describeRecord)
      where T : RecordBase
  {
    foreach (T rec in idlessRecords)
    {
      insertCallback(rec);
      Debug.Print(
          $"WARNING: {describeRecord(rec)} did not have an original ID. "
          + "The record will be added to the end of the table, but any relationships WILL fail.");
    }
  }

  [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$")]
  private static partial Regex DateRegex();
}