using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace XmlApiClient
{
    public static class XmlApiClient
    {
        public static async Task<string> GetXmlAsync(string url, int timeoutSeconds = 30)
        {
            using (var handler = new HttpClientHandler())
            {
                handler.UseDefaultCredentials = true;
                handler.AllowAutoRedirect = false;
                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
                    using (var response = await client.GetAsync(url))
                    {
                        Console.Error.WriteLine("HTTP Status: " + (int)response.StatusCode + " " + response.ReasonPhrase);
                        response.EnsureSuccessStatusCode();
                        return await response.Content.ReadAsStringAsync();
                    }
                }
            }
        }
    }
}
