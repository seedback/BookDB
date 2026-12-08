namespace BookDB.Models;

public class Author
{
  public long? Id { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public long? ParentId { get; set; }
  public string? DateRegistered { get; set; }
  public string? DateUpdated { get; set; }
}