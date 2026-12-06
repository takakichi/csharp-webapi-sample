using System;
using System.Configuration;
using System.Net.Http;

internal class Program
{
    static int Main(string[] args)
    {
        try
        {
            Console.WriteLine("バッチ処理開始");
            string url = ConfigurationManager.AppSettings["WebServiceUrl"];
            if (args.Length > 0)
                url = args[0];

            string connectionString = ConfigurationManager
                .ConnectionStrings["MainDb"].ConnectionString;

            string xml;
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromSeconds(30);
                var client = new WebServiceClient(httpClient);
                xml = client.GetXmlAsync(url).GetAwaiter().GetResult();
            }

            var parser = new XmlDataParser();
            var items = parser.Parse(xml);
            Console.WriteLine("取得件数: " + items.Count);

            var database = new DatabaseService(connectionString);
            database.Save(items);
            Console.WriteLine("バッチ処理正常終了");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.ToString());
            return 1;
        }
    }
}
