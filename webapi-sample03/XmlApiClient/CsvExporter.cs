using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace XmlApiClient
{
    public static class CsvExporter
    {
        public static void Export(List<Dictionary<string, string>> records, string filePath)
        {
            if (records == null || records.Count == 0)
                throw new InvalidDataException("No records to export.");
            var headers = new List<string>();
            var headerSet = new HashSet<string>(StringComparer.Ordinal);
            foreach (var record in records)
                foreach (var key in record.Keys)
                    if (headerSet.Add(key)) headers.Add(key);
            using (var writer = new StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                writer.WriteLine(string.Join(",", headers.Select(Escape)));
                foreach (var record in records)
                {
                    var values = new List<string>();
                    foreach (var header in headers)
                    {
                        string value;
                        if (!record.TryGetValue(header, out value)) value = string.Empty;
                        values.Add(Escape(value));
                    }
                    writer.WriteLine(string.Join(",", values));
                }
            }
        }
        private static string Escape(string value)
        {
            if (value == null) return string.Empty;
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\r") || value.Contains("\n"))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
