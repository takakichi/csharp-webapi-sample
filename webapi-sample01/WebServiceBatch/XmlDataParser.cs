using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

public class XmlDataParser
{
    public List<ItemData> Parse(string xml)
    {
        var doc = XDocument.Parse(xml);
        return doc.Descendants("Item")
            .Select(x => new ItemData
            {
                Id = (int)x.Element("Id"),
                Name = (string)x.Element("Name"),
                Price = (decimal)x.Element("Price")
            })
            .ToList();
    }
}
