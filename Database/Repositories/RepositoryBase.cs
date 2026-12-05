using Microsoft.Data.Sqlite;

namespace BookDB.Database.Repositories;

public abstract class RepositoryBase
{
  protected static string? GetReaderStringOrNull(
      SqliteDataReader reader,
      string column)
  {
    int index = reader.GetOrdinal(column);
    return reader.IsDBNull(index)
        ? null
        : reader.GetString(index);
  }

  protected static int? GetReaderIntOrNull(SqliteDataReader reader,
                                           string column)
  {
    int index = reader.GetOrdinal(column);
    return reader.IsDBNull(index)
        ? null
        : reader.GetInt32(index);
  }

  protected static long? GetReaderLongOrNull(SqliteDataReader reader,
                                             string column)
  {
    int index = reader.GetOrdinal(column);
    return reader.IsDBNull(index)
        ? null
        : reader.GetInt64(index);
  }
}