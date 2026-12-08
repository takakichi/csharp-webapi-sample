string apiUrl =
    "http://server/api/GetEmployee";

// WebAPIに渡す引数
var parameters = new Dictionary<string, string>
{
    { "Department", "001" },
    { "Status", "1" }
};

// XMLから取得する項目
string[] fields =
{
    ApiXmlDefinition.EmployeeId,
    ApiXmlDefinition.EmployeeName
};

// WebAPIの実行
var results = await WebApiClient.GetDataAsync(
    apiUrl,
    parameters,
    fields,
    ApiXmlDefinition.RecordXPath);

// 取得結果の確認
foreach (var row in results)
{
    Console.WriteLine(
        row[ApiXmlDefinition.EmployeeId] + "," +
        row[ApiXmlDefinition.EmployeeName]);
}