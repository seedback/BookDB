using System;
using System.Collections.Generic;
using BookDB.Models;
using Microsoft.Data.Sqlite;
using static BookDB.Database.Repositories.RepositoryUtils;

namespace BookDB.Database.Repositories;

public readonly record struct BookId(long Value);

public static class BooksRepository
{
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
      books.Add(ReadBook(reader));
    }

    return books;
  }

  public static long GetCount()
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          SELECT COUNT(*)
                          FROM Books;
                          """;

    return Convert.ToInt64(command.ExecuteScalar());
  }

  public static List<BookRecord> GetPage(int offset, int count)
  {
    ArgumentOutOfRangeException.ThrowIfNegative(offset);
    ArgumentOutOfRangeException.ThrowIfNegative(count);

    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          SELECT *
                          FROM Books
                          ORDER BY Id
                          LIMIT $count
                          OFFSET $offset;
                          """;

    command.Parameters.AddWithValue("$count", count);
    command.Parameters.AddWithValue("$offset", offset);

    using SqliteDataReader reader = command.ExecuteReader();

    List<BookRecord> bookRecordss = [];

    while (reader.Read())
    {
      Book book = ReadBook(reader);
      bookRecordss.Add((BookRecord)book);
    }

    return bookRecordss;
  }

  private static Book ReadBook(SqliteDataReader reader)
  {
    return new Book
    {
        Id = reader.GetInt64(reader.GetOrdinal("Id")),
        Title = reader.GetString(reader.GetOrdinal("Title")),
        OriginalTitle = GetReaderStringOrNull(reader, "OriginalTitle"),
        YearWritten = GetReaderIntOrNull(reader, "YearWritten"),
        YearPrinted = GetReaderIntOrNull(reader, "YearPrinted"),
        Isbn = GetReaderStringOrNull(reader, "ISBN"),
        DateRegistered = GetReaderStringOrNull(reader, "DateRegistered"),
        DateUpdated = GetReaderStringOrNull(reader, "DateUpdated"),
    };
  }

  public static BookId Insert(Book book)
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

    return new BookId(Convert.ToInt64(command.ExecuteScalar()));
  }

  public static void Delete(BookId id)
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          DELETE FROM Books
                          WHERE Id = $id;
                          """;

    command.Parameters.AddWithValue("$id", id.Value);

    command.ExecuteNonQuery();
  }
}
