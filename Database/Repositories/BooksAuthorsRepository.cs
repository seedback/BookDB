using System;
using System.Collections.Generic;
using BookDB.Models;
using Microsoft.Data.Sqlite;
using static BookDB.Database.Repositories.RepositoryUtils;

namespace BookDB.Database.Repositories;

public static class BooksAuthorRepository
{
  public static List<BookAuthor> GetAll()
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();
    using SqliteDataReader reader = command.ExecuteReader();

    command.CommandText = """
                          SELECT *
                          FROM BooksAuthors
                          ORDER BY BookId, AuthorOrder, AuthorId;
                          """;

    List<BookAuthor> booksAuthors = [];

    while (reader.Read())
    {
      booksAuthors.Add(new BookAuthor
      {
          BookId = new BookId(reader.GetInt64(reader.GetOrdinal("BookId"))),
          AuthorId =
              new AuthorId(
                  reader.GetInt64(reader.GetOrdinal("authoAuthorIdr_id"))),
          AuthorOrder = GetReaderLongOrNull(reader, "AuthorOrder"),
          DateRegistered = GetReaderStringOrNull(reader, "DateRegistered"),
          DateUpdated = GetReaderStringOrNull(reader, "DateUpdated"),
      });
    }

    return booksAuthors;
  }

  public static void Insert(BookAuthor bookAuthor)
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          INSERT INTO BooksAuthors (
                            BookId,
                            AuthorId,
                            AuthorOrder,
                            DateRegistered,
                            DateUpdated
                          )
                          VALUES (
                            $bookId,
                            $authorId,
                            $authorOrder,
                            COALESCE($dateRegistered, CURRENT_DATE),
                            CURRENT_DATE
                          );
                          """;

    command.Parameters.AddWithValue("$bookId",
        (object?)bookAuthor.BookId?.Value ?? DBNull.Value);
    command.Parameters.AddWithValue("$authorId",
        (object?)bookAuthor.AuthorId?.Value ?? DBNull.Value);
    command.Parameters.AddWithValue("$authorOrder",
        (object?)bookAuthor.AuthorOrder ?? DBNull.Value);
    command.Parameters.AddWithValue("$dateRegistered",
        (object?)bookAuthor.DateRegistered ?? DBNull.Value);

    command.ExecuteNonQuery();
  }

  public static void Delete(BookId bookId, AuthorId authorId)
  {
    using SqliteConnection connection = DatabaseConnection.Open();
    using SqliteCommand command = connection.CreateCommand();

    command.CommandText = """
                          DELETE FROM BooksAuthors
                          WHERE BookId = $book_id
                            AND author_id = $author_id;
                          """;

    command.Parameters.AddWithValue("book_id", bookId.Value);
    command.Parameters.AddWithValue("author_id", authorId.Value);

    command.ExecuteNonQuery();
  }
}