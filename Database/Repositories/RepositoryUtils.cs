using Microsoft.Data.Sqlite;

namespace BookDB.Database.Repositories;

public static class RepositoryUtils
{
  public static string? GetReaderStringOrNull(
      SqliteDataReader reader,
      string column)
  {
    int index = reader.GetOrdinal(column);
    return reader.IsDBNull(index)
        ? null
        : reader.GetString(index);
  }

  public static int? GetReaderIntOrNull(SqliteDataReader reader,
                                           string column)
  {
    int index = reader.GetOrdinal(column);
    return reader.IsDBNull(index)
        ? null
        : reader.GetInt32(index);
  }

  public static long? GetReaderLongOrNull(SqliteDataReader reader,
                                             string column)
  {
    int index = reader.GetOrdinal(column);
    return reader.IsDBNull(index)
        ? null
        : reader.GetInt64(index);
  }
}