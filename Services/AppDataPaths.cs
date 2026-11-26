using System;
using System.IO;

namespace Avalonia_Test.Services;

public static class AppDataPaths
{
  public static string DataDirectory { get; } =
    Path.Combine(AppContext.BaseDirectory, "Data");

  public static string Database =>
    Path.Combine(DataDirectory, "database.sqlite");

  public static string ColumnLayout =>
    Path.Combine(DataDirectory, "column-layout.json");

  public static string Settings =>
    Path.Combine(DataDirectory, "settings.json");

  static AppDataPaths()
  {
    Directory.CreateDirectory(DataDirectory);
  }
}