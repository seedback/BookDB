using System;
using System.Collections.Generic;
using BookDB.Models;

namespace BookDB.Database.Repositories;

public class BookRepository
{
  public List<Book> GetAll()
  {
    using var connection = DatabaseConnection.Open();
    using var command = connection.CreateCommand();

    command.CommandText = """
      SELECT Id, Title, ISBN, PublicationYear
      FROM Books
      ORDER BY Title;
      """;

    using var reader = command.ExecuteReader();

    var books = new List<Book>();

    while (reader.Read())
    {
      books.Add(new Book
      {
        Id = reader.GetInt64(0),
        Title = reader.GetString(1),
        ISBN = reader.IsDBNull(2)
          ? null
          : reader.GetString(2),
        PublicationYear = reader.IsDBNull(3)
          ? null
          : reader.GetInt32(3)
      });
    }

    return books;
  }

  public long Insert(Book book)
  {
    using var connection = DatabaseConnection.Open();
    using var command = connection.CreateCommand();

    command.CommandText = """
      INSERT INTO Books (
        Title,
        ISBN,
        PublicationYear
      )
      VALUES (
        $title,
        $isbn,
        $publicationYear
      )
      RETURNING Id;
      """;

    command.Parameters.AddWithValue(
      "$title", book.Title
    );

    command.Parameters.AddWithValue(
      "$isbn", (object?)book.ISBN ?? DBNull.Value
    );

    command.Parameters.AddWithValue(
      "$publicationYear",
      (object?)book.PublicationYear ?? DBNull.Value
    );

    return Convert.ToInt64(command.ExecuteScalar());
  }

  public void Delete(long id)
  {
    using var connection = DatabaseConnection.Open();
    using var command = connection.CreateCommand();

    command.CommandText = """
      DELETE FROM Books
      WHERE Id = $id;
      """;

    command.Parameters.AddWithValue("$id", id);

    command.ExecuteNonQuery();
  }
}