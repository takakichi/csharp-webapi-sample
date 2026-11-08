using System;
using System.Net;
using System.Text;
using System.Threading;

internal class Program
{
    static void Main(string[] args)
    {
        string url = "http://localhost:8080/";
        using (var listener = new HttpListener())
        {
            listener.Prefixes.Add(url);
            listener.Start();
            Console.WriteLine("モックWebサービス起動");
            Console.WriteLine("URL: " + url);
            Console.WriteLine("終了するには Ctrl+C");
            while (true)
            {
                HttpListenerContext context;
                try { context = listener.GetContext(); }
                catch (HttpListenerException) { break; }
                ProcessRequest(context);
            }
        }
    }

    static void ProcessRequest(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;
        Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " " + request.HttpMethod + " " + request.RawUrl);
        string xml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<Result>
  <Items>
    <Item><Id>100</Id><Name>商品A</Name><Price>1500</Price></Item>
    <Item><Id>101</Id><Name>商品B</Name><Price>2000</Price></Item>
  </Items>
</Result>";
        try
        {
            if (request.HttpMethod != "GET" || request.Url.AbsolutePath != "/service/getdata")
            {
                response.StatusCode = 404;
                return;
            }
            string mode = request.QueryString["mode"];
            if (mode == "error")
            {
                response.StatusCode = 500;
                return;
            }
            if (mode == "timeout") Thread.Sleep(35000);
            if (mode == "invalid") xml = "<Result><Items><Item>";
            if (mode == "empty") xml = "<Result><Items /></Result>";

            byte[] buffer = Encoding.UTF8.GetBytes(xml);
            response.StatusCode = 200;
            response.ContentType = "application/xml";
            response.ContentEncoding = Encoding.UTF8;
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
        }
        finally
        {
            response.Close();
        }
    }
}
