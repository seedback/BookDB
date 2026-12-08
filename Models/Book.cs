namespace BookDB.Models;

public class Book : RecordBase
{
  public string? Title { get; set; }
  public string? OriginalTitle { get; set; }
  public int? YearWritten { get; set; }
  public int? YearTranslated { get; set; }
  public int? YearPrinted { get; set; }
  public string? Isbn { get; set; }
  public string? DateRegistered { get; set; }
  public string? DateUpdated { get; set; }
}