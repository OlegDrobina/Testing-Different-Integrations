using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TestingDifferentIntegrations
{
    internal class ODataIntegration
    {
        public static void ExecuteODataGetRequest()
        {
            #pragma warning disable SYSLIB0014 // Type or member is obsolete
            var odataGetRequest = WebRequest.Create(IntegrationConstants.ODATA_SERVICE_ACCOUNTS_URI) as HttpWebRequest;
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

        public static void ExecuteODataPostRequest(int iteration)
        {
            ExecutionTimeLogger.LogStartExecutionTime("OData POST request", iteration);
            string accountName = "Test Account from OData POST ";
            #pragma warning disable SYSLIB0014 // Type or member is obsolete
            var odataPostRequest = WebRequest.Create(IntegrationConstants.ODATA_SERVICE_ACCOUNTS_URI) as HttpWebRequest;
            #pragma warning restore SYSLIB0014 // Type or member is obsolete
            #pragma warning disable CS8602 // Dereference of a possibly null reference.
            odataPostRequest.Method = "POST";
            #pragma warning restore CS8602 // Dereference of a possibly null reference.
            odataPostRequest.ContentType = "application/json";
            odataPostRequest.CookieContainer = CreatioAuthentication.AuthCookie;
            odataPostRequest.Headers.Add("BPMCSRF", CreatioAuthentication.CsrfToken);
            string executionCount = iteration.ToString();
            accountName += executionCount;
            Console.WriteLine("Creating account with name: " + accountName);
            using (var requestStream = odataPostRequest.GetRequestStream())
            {
                using var writer = new StreamWriter(requestStream);
                writer.Write(@"{""Name"":""" + accountName + @"""}");
            }
            using (var response = (HttpWebResponse)odataPostRequest.GetResponse())
            {
                using var reader = new StreamReader(response.GetResponseStream());
                string responseText = reader.ReadToEnd();
                //Console.WriteLine(responseText);
            }
            ExecutionTimeLogger.LogEndExecutionTime("OData POST request", iteration);
        }
    }
}
