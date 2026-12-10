using BookDB.Database.Repositories;

namespace BookDB.Models;

public class BookAuthor : RecordBase
{
  public BookId? BookId { get; set; }
  public AuthorId? AuthorId { get; set; }
  public long? AuthorOrder { get; set; }
}