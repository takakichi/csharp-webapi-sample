using System;
using System.Net;
using System.Xml;

namespace XmlWebServiceBatch
{
    public sealed class WebServiceClient
    {
        private readonly string _url;
        public WebServiceClient(string url) { _url = url; }

        public XmlNode GetEmployee(string employeeId)
        {
            // Web参照名 EmployeeService、生成プロキシクラス名 EmployeeService を想定。
            // 実際のWSDLに合わせてクラス名・メソッド名・戻り値を調整してください。
            using (var service = new EmployeeService.EmployeeService())
            {
                service.Url = _url;
                service.Timeout = 60000;
                // モックが匿名アクセスの場合も設定可。本番の認証方式に応じて調整。
                service.Credentials = CredentialCache.DefaultCredentials;
                return service.GetEmployee(employeeId);
            }
        }
    }
}
