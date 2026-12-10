using System.Collections.Generic;
using System.Xml.Linq;
using BookDB.Database.Repositories;
using BookDB.Models;

namespace BookDB.Database.Importing;

public static class AuthorsImporter
{
  public static Dictionary<XmlId, AuthorId> ImportAuthorsTable(string? filePath)
  {
    List<XElement> authorsTable = AccessXmlReader.ReadTable(filePath, "Author");
    List<Author> idLessAuthors = [];
    Dictionary<XmlId, AuthorId> idMap = [];

    foreach (XElement authorElement in authorsTable)
    {
      Author author = new();
      string id = authorElement.Element("id")?.Value ?? "-1";
      string? firstName = authorElement.Element("first_name")?.Value;
      string? lastName = authorElement.Element("last_name")?.Value;
      string? parentId = authorElement.Element("parent_id")?.Value;
      string? dateRegistered = authorElement.Element("date_registered")?.Value;

      if (!ImporterUtils.HasAnyValue(
              [firstName, lastName], "first and last name", "author", id))
        continue;

      author.Id = long.Parse(id);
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

    return idMap;
  }
}