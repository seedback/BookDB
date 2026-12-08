using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace BookDB.Database;

public static partial class DatabaseInitializer
{
  private const string MigrationPrefix = "Database.Migrations.";

  private sealed record Migration(
      int Version,
      string ResourceName
  );

  public static void Initialize()
  {
    Migration[] migrations = GetMigrations();

    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteTransaction transaction = connection.BeginTransaction();

    int currentVersion = GetDatabaseVersion(
        connection, transaction
    );

    int latestVersion = migrations[^1].Version;

    if (currentVersion > latestVersion)
    {
      throw new InvalidOperationException(
          "The database belongs to a newer application version."
      );
    }

    foreach (Migration migration in migrations)
    {
      if (migration.Version <= currentVersion)
        continue;

      ApplyMigration(connection, transaction, migration);
    }

    transaction.Commit();
  }

  private static Migration[] GetMigrations()
  {
    Assembly assembly = typeof(DatabaseInitializer).Assembly;

    Migration[] migrations =
    [
        .. assembly
            .GetManifestResourceNames()
            .Where(name =>
                name.StartsWith(MigrationPrefix, StringComparison.Ordinal)
                && name.EndsWith(".sql", StringComparison.Ordinal)
            )
            .Select(name =>
            {
              string filename = name[MigrationPrefix.Length..];
              Match match = MigrationFilenameRegex().Match(filename);

              if (!match.Success)
              {
                throw new InvalidOperationException(
                    $"Invalid migration filename: {filename}"
                );
              }

              int version = int.Parse(
                  match.Groups[1].Value,
                  CultureInfo.InvariantCulture
              );

              return new Migration(version, name);
            })
            .OrderBy(migration => migration.Version)
    ];

    if (migrations.Length == 0)
    {
      throw new InvalidOperationException(
          "No database migrations were found."
      );
    }

    for (int i = 0; i < migrations.Length; i++)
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
    using SqliteCommand command = connection.CreateCommand();

    command.Transaction = transaction;
    command.CommandText = "PRAGMA user_version;";

    return Convert.ToInt32(command.ExecuteScalar());
  }

  private static void ApplyMigration(
      SqliteConnection connection,
      SqliteTransaction transaction,
      Migration migration)
  {
    Assembly assembly = typeof(DatabaseInitializer).Assembly;

    using Stream stream = assembly.GetManifestResourceStream(
        migration.ResourceName
    ) ?? throw new InvalidOperationException(
        $"Migration not found: {migration.ResourceName}"
    );

    using StreamReader reader = new(stream);
    using SqliteCommand command = connection.CreateCommand();

    command.Transaction = transaction;
    command.CommandText = reader.ReadToEnd();
    command.ExecuteNonQuery();

    command.CommandText =
        $"PRAGMA user_version = {migration.Version};";

    command.ExecuteNonQuery();
  }

  [GeneratedRegex(@"^(\d+)_.+\.sql$")]
  private static partial Regex MigrationFilenameRegex();
}