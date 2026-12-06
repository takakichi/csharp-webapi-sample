using System;
using System.Net.Http;
using System.Security.Principal;
using System.Threading.Tasks;

namespace XmlApiClient
{
    class Program
    {
        static int Main(string[] args)
        {
            Uri uri;
            if (args.Length != 3 || !Uri.TryCreate(args[0], UriKind.Absolute, out uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                Console.Error.WriteLine("Usage: XmlApiClient.exe \"URL\" \"XPath\" \"CSV File\"");
                return 1;
            }
            try
            {
                using (var identity = WindowsIdentity.GetCurrent())
                    Console.WriteLine("User: " + identity.Name);
                Console.WriteLine("URL: " + uri);
                string xml = XmlApiClient.GetXmlAsync(uri.AbsoluteUri).GetAwaiter().GetResult();
                var records = XmlListConverter.Convert(xml, args[1]);
                Console.WriteLine("Records: " + records.Count);
                if (records.Count == 0)
                {
                    Console.Error.WriteLine("No matching records.");
                    return 4;
                }
                CsvExporter.Export(records, args[2]);
                Console.WriteLine("Output: " + args[2]);
                Console.WriteLine("Completed.");
                return 0;
            }
            catch (HttpRequestException ex) { Console.Error.WriteLine(ex.Message); return 2; }
            catch (TaskCanceledException) { Console.Error.WriteLine("Request timed out."); return 3; }
            catch (Exception ex) { Console.Error.WriteLine(ex.ToString()); return 9; }
        }
    }
}
