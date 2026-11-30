using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace BookDB.Database;

public static class DatabaseInitializer
{
  private const string MigrationPrefix = "Database.Migrations.";

  private sealed record Migration(
    int Version,
    string ResourceName
  );

  public static void Initialize()
  {
    var migrations = GetMigrations();

    using var connection = DatabaseConnection.Open();
    using var transaction = connection.BeginTransaction();

    var currentVersion = GetDatabaseVersion(
      connection, transaction
    );

    var latestVersion = migrations[^1].Version;

    if (currentVersion > latestVersion)
    {
      throw new InvalidOperationException(
        "The database belongs to a newer application version."
      );
    }

    foreach (var migration in migrations)
    {
      if (migration.Version <= currentVersion)
        continue;

      ApplyMigration(connection, transaction, migration);
    }

    transaction.Commit();
  }

  private static Migration[] GetMigrations()
  {
    var assembly = typeof(DatabaseInitializer).Assembly;

    var migrations = assembly
      .GetManifestResourceNames()
      .Where(name =>
        name.StartsWith(MigrationPrefix, StringComparison.Ordinal)
        && name.EndsWith(".sql", StringComparison.Ordinal)
      )
      .Select(name =>
      {
        var filename = name[MigrationPrefix.Length..];
        var match = Regex.Match(filename, @"^(\d+)_.+\.sql$");

        if (!match.Success)
        {
          throw new InvalidOperationException(
            $"Invalid migration filename: {filename}"
          );
        }

        var version = int.Parse(
          match.Groups[1].Value,
          CultureInfo.InvariantCulture
        );

        return new Migration(version, name);
      })
      .OrderBy(migration => migration.Version)
      .ToArray();

    if (migrations.Length == 0)
    {
      throw new InvalidOperationException(
        "No database migrations were found."
      );
    }

    for (var i = 0; i < migrations.Length; i++)
    {
      if (migrations[i].Version != i + 1)
      {
        throw new InvalidOperationException(
          $"Missing or duplicate migration version: {i + 1}"
        );
      }
    }

    return migrations;
  }

  private static int GetDatabaseVersion(
    SqliteConnection connection,
    SqliteTransaction transaction)
  {
    using var command = connection.CreateCommand();

    command.Transaction = transaction;
    command.CommandText = "PRAGMA user_version;";

    return Convert.ToInt32(command.ExecuteScalar());
  }

  private static void ApplyMigration(
    SqliteConnection connection,
    SqliteTransaction transaction,
    Migration migration)
  {
    var assembly = typeof(DatabaseInitializer).Assembly;

    using var stream = assembly.GetManifestResourceStream(
      migration.ResourceName
    ) ?? throw new InvalidOperationException(
      $"Migration not found: {migration.ResourceName}"
    );

    using var reader = new StreamReader(stream);
    using var command = connection.CreateCommand();

    command.Transaction = transaction;
    command.CommandText = reader.ReadToEnd();
    command.ExecuteNonQuery();

    command.CommandText =
      $"PRAGMA user_version = {migration.Version};";

    command.ExecuteNonQuery();
  }
}