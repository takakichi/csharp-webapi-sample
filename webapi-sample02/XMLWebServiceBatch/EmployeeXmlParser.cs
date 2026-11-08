using System;
using System.Collections.Generic;
using System.Xml;

namespace XmlWebServiceBatch
{
    public sealed class Employee
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public static class EmployeeXmlParser
    {
        public static List<Employee> Parse(XmlNode root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            var employees = new List<Employee>();
            // モックの戻り値は名前空間なしの <Employees> を想定。
            // ローカル名を使い、外側に名前空間があるケースにも対応。
            XmlNodeList nodes = root.SelectNodes(".//*[local-name()='Employee']");
            if (root.LocalName == "Employee")
                throw new FormatException("Employee単体の戻り値は未対応です。");
            foreach (XmlNode node in nodes)
            {
                string id = node.SelectSingleNode("*[local-name()='Id']")?.InnerText;
                string name = node.SelectSingleNode("*[local-name()='Name']")?.InnerText;
                if (string.IsNullOrWhiteSpace(id) || name == null)
                    throw new FormatException("社員データのIdまたはNameが不正です。");
                employees.Add(new Employee { Id = id, Name = name });
            }
            return employees;
        }
    }
}
