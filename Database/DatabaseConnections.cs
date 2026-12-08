using Microsoft.Data.Sqlite;
using BookDB.Services;

namespace BookDB.Database;

public static class DatabaseConnection
{
  private static readonly string ConnectionString =
      new SqliteConnectionStringBuilder
      {
          DataSource = AppDataPaths.Database,
          Mode = SqliteOpenMode.ReadWriteCreate,
          ForeignKeys = true
      }.ToString();

  public static SqliteConnection Open()
  {
    SqliteConnection connection = new(ConnectionString);

    try
    {
      connection.Open();
      return connection;
    }
    catch
    {
      connection.Dispose();
      throw;
    }
  }
}