using System;
using System.Collections.Generic;
using BookDB.Models;
using Microsoft.Data.Sqlite;
using static BookDB.Database.Repositories.RepositoryUtils;

namespace BookDB.Database.Repositories;

public class BookRepository
{
  private BookRepository()
  {
  }

  public static List<Book> GetAll()
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          SELECT *
                          FROM Books
                          ORDER BY Title;
                          """;

    using SqliteDataReader reader = command.ExecuteReader();

    List<Book> books = [];

    while (reader.Read())
    {
      books.Add(new Book
      {
          Id = reader.GetInt64(reader.GetOrdinal("Id")),
          Title = reader.GetString(reader.GetOrdinal("Title")),
          OriginalTitle = GetReaderStringOrNull(reader, "OriginalTitle"),
          YearWritten = GetReaderIntOrNull(reader, "YearWritten"),
          YearPrinted = GetReaderIntOrNull(reader, "YearPrinted"),
          Isbn = GetReaderStringOrNull(reader, "ISBN"),
          DateRegistered = GetReaderStringOrNull(reader, "DateRegistered"),
          DateUpdated = GetReaderStringOrNull(reader, "DateUpdated"),
      });
    }

    return books;
  }

  public static long Insert(Book book)
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          INSERT INTO Books (
                            Title,
                            OriginalTitle,
                            YearWritten,
                            YearTranslated,
                            YearPrinted,
                            ISBN,
                            DateRegistered,
                            DateUpdated
                          )
                          VALUES (
                            $title,
                            $originalTitle,
                            $yearWritten,
                            $yearTranslated,
                            $yearPrinted,
                            $isbn,
                            COALESCE($dateRegistered, CURRENT_DATE),
                            CURRENT_DATE
                          )
                          RETURNING Id;
                          """;

    command.Parameters.AddWithValue("$title", book.Title);
    command.Parameters.AddWithValue("$originalTitle",
        (object?)book.OriginalTitle ?? DBNull.Value);
    command.Parameters.AddWithValue("$yearWritten",
        (object?)book.YearWritten ?? DBNull.Value);
    command.Parameters.AddWithValue("$yearTranslated",
        (object?)book.YearTranslated ?? DBNull.Value);
    command.Parameters.AddWithValue("$yearPrinted",
        (object?)book.YearPrinted ?? DBNull.Value);
    command.Parameters.AddWithValue("$isbn",
        (object?)book.Isbn ?? DBNull.Value);
    command.Parameters.AddWithValue("$dateRegistered",
        (object?)book.DateRegistered ?? DBNull.Value);
    command.Parameters.AddWithValue("$dateUpdated",
        (object?)book.DateUpdated ?? DBNull.Value);

    return Convert.ToInt64(command.ExecuteScalar());
  }

  public static void Delete(long id)
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          DELETE FROM Books
                          WHERE Id = $id;
                          """;

    command.Parameters.AddWithValue("$id", id);

    command.ExecuteNonQuery();
  }
}
