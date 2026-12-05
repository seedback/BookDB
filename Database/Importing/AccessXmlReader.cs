using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace BookDB.Database.Importing;

public static class AccessXmlReader
{
  public static List<XElement> ReadTable(
      string? filePath,
      string? tableName)
  {
    if (filePath == null || tableName == null) return [];
    XDocument document = XDocument.Load(filePath);

    XElement root = document.Root
                    ?? throw new InvalidDataException(
                        "XML root element is missing.");

    if (root.Name.LocalName != "dataroot")
    {
      throw new InvalidDataException(
          "Invalid Access XML export."
      );
    }

    return
    [
        .. root.Elements().Where(element => element.Name.LocalName == tableName)
    ];
  }
}