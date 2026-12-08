using System;
using System.Collections.Generic;
using BookDB.Models;
using Microsoft.Data.Sqlite;
using static BookDB.Database.Repositories.RepositoryUtils;

namespace BookDB.Database.Repositories;

public static class AuthorRepository
{
  public static List<Author> GetAll()
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          SELECT *
                          FROM Authors
                          ORDER BY LastName, FirstName;
                          """;

    using SqliteDataReader reader = command.ExecuteReader();

    List<Author> authors = [];

    while (reader.Read())
    {
      authors.Add(new Author
      {
          Id = reader.GetInt64(reader.GetOrdinal("Id")),
          FirstName = reader.GetString(reader.GetOrdinal("Title")),
          LastName = GetReaderStringOrNull(reader, "OriginalTitle"),
          ParentId = reader.GetInt64(reader.GetOrdinal("ParentId")),
      });
    }

    return authors;
  }

  public static long Insert(Author author)
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          INSERT INTO Authors (
                            FirstName,
                            LastName,
                            ParentId,
                            DateRegistered,
                            DateUpdated
                          )
                          VALUES (
                            $firstName,
                            $lastName,
                            $parentId,
                            COALESCE($dateRegistered, CURRENT_DATE),
                            CURRENT_DATE
                          )
                          RETURNING Id;
                          """;

    command.Parameters.AddWithValue("$firstName",
        (object?)author.FirstName ?? DBNull.Value);
    command.Parameters.AddWithValue("$lastName",
        (object?)author.LastName ?? DBNull.Value);
    command.Parameters.AddWithValue("$parentId",
        (object?)author.ParentId ?? DBNull.Value);
    command.Parameters.AddWithValue("$dateRegistered",
        (object?)author.DateRegistered ?? DBNull.Value);
    command.Parameters.AddWithValue("$dateUpdated",
        (object?)author.DateUpdated ?? DBNull.Value);

    return Convert.ToInt64(command.ExecuteScalar());
  }

  public static void Delete(long id)
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          DELETE FROM Authors
                          WHERE Id = $id;
                          """;

    command.Parameters.AddWithValue("$id", id);

    command.ExecuteNonQuery();
  }
}