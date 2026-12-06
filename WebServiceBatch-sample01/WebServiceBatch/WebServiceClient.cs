using System;
using System.Net.Http;
using System.Threading.Tasks;

public class WebServiceClient
{
    private readonly HttpClient _httpClient;

    public WebServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<string> GetXmlAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URLが指定されていません。", nameof(url));

        using (var response = await _httpClient.GetAsync(url).ConfigureAwait(false))
        {
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
    }
}
