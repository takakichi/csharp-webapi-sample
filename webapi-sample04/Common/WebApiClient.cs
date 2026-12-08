using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;

public static class WebApiClient
{
    // Windows統合認証
    private static readonly HttpClient Client =
        new HttpClient(new HttpClientHandler
        {
            UseDefaultCredentials = true
        })
        {
            Timeout = TimeSpan.FromSeconds(60)
        };

    /// <summary>
    /// WebAPIを実行し、XMLから指定項目を取得する。
    /// </summary>
    public static async Task<List<Dictionary<string, string>>>
        GetDataAsync(
            string apiUrl,
            Dictionary<string, string> parameters,
            IEnumerable<string> fields,
            string recordXPath)
    {
        // 引数チェック
        if (string.IsNullOrWhiteSpace(apiUrl))
            throw new ArgumentException(nameof(apiUrl));

        if (fields == null)
            throw new ArgumentNullException(nameof(fields));

        if (string.IsNullOrWhiteSpace(recordXPath))
            throw new ArgumentException(nameof(recordXPath));

        // リクエストURLの生成
        string requestUrl = BuildUrl(apiUrl, parameters);

        // WebAPIの呼び出し
        using (HttpResponseMessage response =
            await Client.GetAsync(requestUrl)
                .ConfigureAwait(false))
        {
            // HTTPエラーのチェック
            response.EnsureSuccessStatusCode();

            // XMLデータの取得
            string xml = await response.Content
                .ReadAsStringAsync()
                .ConfigureAwait(false);

            // XMLの解析
            return ParseXml(xml, fields, recordXPath);
        }
    }

    /// <summary>
    /// リクエストURLを生成する。
    /// </summary>
    private static string BuildUrl(
        string apiUrl,
        Dictionary<string, string> parameters)
    {
        if (parameters == null || parameters.Count == 0)
            return apiUrl;

        string query = string.Join("&",
            parameters.Select(p =>
                Uri.EscapeDataString(p.Key) + "=" +
                Uri.EscapeDataString(p.Value ?? "")));

        var builder = new UriBuilder(apiUrl);

        string existingQuery =
            builder.Query.TrimStart('?');

        builder.Query = string.IsNullOrEmpty(existingQuery)
            ? query
            : existingQuery + "&" + query;

        return builder.Uri.AbsoluteUri;
    }

    /// <summary>
    /// XMLから指定された項目を抽出する。
    /// </summary>
    private static List<Dictionary<string, string>> ParseXml(
        string xml,
        IEnumerable<string> fields,
        string recordXPath)
    {
        var results =
            new List<Dictionary<string, string>>();

        string[] fieldNames =
            fields.Distinct().ToArray();

        XDocument document = XDocument.Parse(xml);

        // レコードの抽出
        IEnumerable<XElement> records =
            document.XPathSelectElements(recordXPath);

        foreach (XElement record in records)
        {
            var row = new Dictionary<string, string>();

            foreach (string field in fieldNames)
            {
                XElement element = record.Element(field);

                row[field] = element == null
                    ? null
                    : element.Value;
            }

            results.Add(row);
        }

        return results;
    }
}