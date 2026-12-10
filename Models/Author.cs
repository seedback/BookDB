namespace BookDB.Models;

public class Author : RecordBaseWithId
{
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public long? ParentId { get; set; }
}