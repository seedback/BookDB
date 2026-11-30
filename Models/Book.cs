namespace BookDB.Models;

public class Book
{
  public long Id { get; set; }

  public string Title { get; set; } = string.Empty;

  public string? ISBN { get; set; }

  public int? PublicationYear { get; set; }
}