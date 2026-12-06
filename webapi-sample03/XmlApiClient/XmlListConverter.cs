using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace XmlApiClient
{
    public static class XmlListConverter
    {
        public static List<Dictionary<string, string>> Convert(string xml, string recordXPath)
        {
            var result = new List<Dictionary<string, string>>();
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            XDocument document;
            using (var textReader = new StringReader(xml))
            using (var xmlReader = XmlReader.Create(textReader, settings))
                document = XDocument.Load(xmlReader);
            foreach (var record in document.XPathSelectElements(recordXPath))
            {
                var row = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var element in record.Elements())
                {
                    string name = element.Name.LocalName;
                    if (element.HasElements)
                        throw new InvalidDataException("Nested element: " + name);
                    if (row.ContainsKey(name))
                        throw new InvalidDataException("Duplicate element: " + name);
                    row.Add(name, element.Value);
                }
                if (row.Count == 0)
                    throw new InvalidDataException("Record has no fields.");
                result.Add(row);
            }
            return result;
        }
    }
}
