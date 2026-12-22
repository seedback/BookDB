using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BookDB.Services;

/// <summary>
/// Persists <c>TableView</c> column widths between application sessions, keyed first by a table
/// identifier (e.g. "Books") and then by column header, so manually resized layouts are restored
/// the next time the view is shown.
/// </summary>
public static class TableColumnLayoutService
{
  // Stored next to the executable (in a "Data" subfolder) rather than a per-user profile
  // directory, so the whole app folder stays self-contained and can be copied between machines.
  private static readonly string FilePath = Path.Combine(
      AppContext.BaseDirectory,
      "Data",
      "column-layout.json");

  private static readonly JsonSerializerOptions SerializerOptions =
      new() { WriteIndented = true };

  public static Dictionary<string, double> LoadColumnWidths(string tableKey)
  {
    Dictionary<string, Dictionary<string, double>> all = LoadAll();
    return all.TryGetValue(tableKey, out Dictionary<string, double>? widths)
        ? widths
        : new Dictionary<string, double>();
  }

  public static void SaveColumnWidths(string tableKey,
                                      IReadOnlyDictionary<string, double>
                                          widths)
  {
    Dictionary<string, Dictionary<string, double>> all = LoadAll();
    all[tableKey] = new Dictionary<string, double>(widths);

    try
    {
      string? directory = Path.GetDirectoryName(FilePath);
      if (!string.IsNullOrEmpty(directory))
        Directory.CreateDirectory(directory);

      string json = JsonSerializer.Serialize(all, SerializerOptions);
      File.WriteAllText(FilePath, json);
    }
    catch (IOException)
    {
      // Best-effort persistence: if the layout can't be saved (e.g. permissions), just skip it.
    }
    catch (UnauthorizedAccessException)
    {
      // Best-effort persistence: if the layout can't be saved (e.g. permissions), just skip it.
    }
  }

  private static Dictionary<string, Dictionary<string, double>> LoadAll()
  {
    if (!File.Exists(FilePath))
      return new Dictionary<string, Dictionary<string, double>>();

    try
    {
      var json = File.ReadAllText(FilePath);
      return JsonSerializer
                 .Deserialize<Dictionary<string, Dictionary<string, double>>>(
                     json)
             ?? new Dictionary<string, Dictionary<string, double>>();
    }
    catch (JsonException)
    {
      return new Dictionary<string, Dictionary<string, double>>();
    }
    catch (IOException)
    {
      return new Dictionary<string, Dictionary<string, double>>();
    }
  }
}
