using System;
using System.Configuration;
using System.Xml;

namespace XmlWebServiceBatch
{
    internal class Program
    {
        private static int Main(string[] args)
        {
            try
            {
                string url = ConfigurationManager.AppSettings["WebServiceUrl"];
                string connectionString = ConfigurationManager.ConnectionStrings["MainDb"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(connectionString))
                    throw new ConfigurationErrorsException("WebServiceUrl または MainDb が未設定です。");

                string employeeId = args.Length > 0 ? args[0] : "1001";
                var client = new WebServiceClient(url);
                XmlNode xml = client.GetEmployee(employeeId);
                var employees = EmployeeXmlParser.Parse(xml);
                var repository = new EmployeeRepository(connectionString);
                foreach (var employee in employees)
                    repository.Save(employee.Id, employee.Name);

                Console.WriteLine("正常終了: " + employees.Count + "件");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
                return 1;
            }
        }
    }
}
