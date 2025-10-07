using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TestingDifferentIntegrations
{
    internal class GETRequestDBLoad
    {
        public static void ExecuteODataGetRequest()
        {
            #pragma warning disable SYSLIB0014 // Type or member is obsolete
            var odataGetRequest = WebRequest.Create(IntegrationConstants.ODATA_SERVICE_ACCOUNT_FILTER_URI_ID_COLUMN) as HttpWebRequest;
            #pragma warning restore SYSLIB0014 // Type or member is obsolete
            #pragma warning disable CS8602 // Dereference of a possibly null reference.
            odataGetRequest.Method = "GET";
            #pragma warning restore CS8602 // Dereference of a possibly null reference.
            odataGetRequest.ContentType = "application/json";
            odataGetRequest.CookieContainer = CreatioAuthentication.AuthCookie;
            using (var response = (HttpWebResponse)odataGetRequest.GetResponse())
            {
                using var reader = new System.IO.StreamReader(response.GetResponseStream());
                string responseText = reader.ReadToEnd();
                Console.WriteLine("Response from OData GET request:");
                Console.WriteLine(responseText);
            }
            Console.WriteLine("OData GET request executed.");
        }
    }
}
