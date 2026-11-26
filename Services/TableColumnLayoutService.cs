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

    public static Dictionary<string, double> LoadColumnWidths(string tableKey)
    {
        var all = LoadAll();
        return all.TryGetValue(tableKey, out var widths)
            ? widths
            : new Dictionary<string, double>();
    }

    public static void SaveColumnWidths(string tableKey, IReadOnlyDictionary<string, double> widths)
    {
        var all = LoadAll();
        all[tableKey] = new Dictionary<string, double>(widths);

        try
        {
            var directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var json = JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true });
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
            return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, double>>>(json)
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
