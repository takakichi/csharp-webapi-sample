using System;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;

namespace MockEmployeeService
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class EmployeeService : WebService
    {
        [WebMethod]
        public XmlNode GetEmployee(string employeeId)
        {
            // 簡易試験用: 0=0件、FAULT=SOAP Fault、SLOW=70秒待機、それ以外=2件。
            if (employeeId == "FAULT")
                throw new SoapException("テスト用SOAPエラー", SoapException.ServerFaultCode);
            if (employeeId == "SLOW") Thread.Sleep(70000);
            string xml = employeeId == "0" ? "<Employees />" : @"
<Employees>
  <Employee><Id>1001</Id><Name>山田太郎</Name></Employee>
  <Employee><Id>1002</Id><Name>鈴木一郎</Name></Employee>
</Employees>";
            var document = new XmlDocument();
            document.LoadXml(xml);
            return document.DocumentElement;
        }
    }
}
