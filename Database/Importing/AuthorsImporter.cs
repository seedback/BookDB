using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Linq;
using BookDB.Database.Repositories;
using BookDB.Models;

namespace BookDB.Database.Importing;

public static class AuthorsImporter
{
  public static void ImportAuthorsTable(string? filePath)
  {
    List<XElement> authorTable = AccessXmlReader.ReadTable(filePath, "Author");

    foreach (XElement authorElement in authorTable)
    {
      string? firstName = authorElement.Element("first_name")?.Value;
      string? lastName = authorElement.Element("last_name")?.Value;
      string? parentId = authorElement.Element("parent_id")?.Value;
      string? dateRegistered = authorElement.Element("date_registered")?.Value;

      Author author = new();
      if (firstName == null && lastName == null)
      {
        Debug.Print(
            $"Missing first and last name on imported author ID {authorElement.Element("id")?.Value}");
        continue;
      }

      author.FirstName = firstName;
      author.LastName = lastName;
      if (parentId != null) author.ParentId = long.Parse(parentId);
      author.DateRegistered = ImporterUtils.GetDateOrNullFromString(dateRegistered);

      AuthorRepository.Insert(author);
    }
  }
}