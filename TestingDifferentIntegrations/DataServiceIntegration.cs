using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TestingDifferentIntegrations
{
    internal class DataServiceIntegration
    {
        public static void ExecuteDataServiceInsertQuery(int iteration)
        {
            ExecutionTimeLogger.LogStartExecutionTime("DataService insert request", iteration);
            string accountName = "Test Account from DataService Insert POST ";
            var dataServicePostRequest = WebRequest.Create(IntegrationConstants.DATASERVICE_INSERT_QUERY_URI) as HttpWebRequest;
            dataServicePostRequest.Method = "POST";
            dataServicePostRequest.ContentType = "application/json";
            dataServicePostRequest.CookieContainer = CreatioAuthentication.AuthCookie;
            dataServicePostRequest.Headers.Add("BPMCSRF", CreatioAuthentication.CsrfToken);
            string executionCount = iteration.ToString();
            accountName += executionCount;
            Console.WriteLine("Creating account with name: " + accountName);
            using (var requestStream = dataServicePostRequest.GetRequestStream())
            {
                using (var writer = new StreamWriter(requestStream))
                {
                    string requestBody = DataServiceRequestBody.GetInsertRequestBody(accountName);
                    writer.Write(requestBody);
                }
            }
            using (var response = (HttpWebResponse)dataServicePostRequest.GetResponse())
            {
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                }
            }
            ExecutionTimeLogger.LogEndExecutionTime("DataService insert request", iteration);
        }
    }
}
