namespace BookDB.Models;

public class Book : RecordBaseWithId
{
  public string? Title { get; set; }
  public string? OriginalTitle { get; set; }
  public int? YearWritten { get; set; }
  public int? YearTranslated { get; set; }
  public int? YearPrinted { get; set; }
  public string? Isbn { get; set; }
}