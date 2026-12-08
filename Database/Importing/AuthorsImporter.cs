using System.Collections.Generic;
using System.Xml.Linq;
using BookDB.Database.Repositories;
using BookDB.Models;

namespace BookDB.Database.Importing;

public static class AuthorsImporter
{
  public static void ImportAuthorsTable(string? filePath)
  {
    List<XElement> authorTable = AccessXmlReader.ReadTable(filePath, "Author");
    List<Author> idLessAuthors = [];
    Dictionary<long, long> idMap = [];

    foreach (XElement authorElement in authorTable)
    {
      Author author = new();
      string id = authorElement.Element("id")?.Value ?? "-1";
      string? firstName = authorElement.Element("first_name")?.Value;
      string? lastName = authorElement.Element("last_name")?.Value;
      string? parentId = authorElement.Element("parent_id")?.Value;
      string? dateRegistered = authorElement.Element("date_registered")?.Value;

      if (ImporterUtils.HasAnyValue([firstName, lastName], "title", "book", id))
        continue;

      author.FirstName = firstName;
      author.LastName = lastName;
      if (parentId != null) author.ParentId = long.Parse(parentId);
      author.DateRegistered =
          ImporterUtils.GetDateOrNullFromString(dateRegistered);

      ImporterUtils.InsertRecord(author, idLessAuthors, idMap,
          AuthorRepository.Insert);
    }

    ImporterUtils.InsertIdLessRecords(
        idLessAuthors, AuthorRepository.Insert,
        author =>
            $"Author with first name {author.FirstName} and last name {author.LastName}");
  }
}