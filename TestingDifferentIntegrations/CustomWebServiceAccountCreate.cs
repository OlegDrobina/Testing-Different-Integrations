using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TestingDifferentIntegrations
{
    internal class CustomWebServiceAccountCreate
    {
        public static void ExecuteCustomWebServiceAccountCreate(int iteration)
        {
            ExecutionTimeLogger.LogStartExecutionTime("CustomWebService account create", iteration);
            string accountName = "Test Account from Custom WebService Create ";
            string executionCount = iteration.ToString();
            accountName += executionCount;
            var customWebServiceCreateRequest = WebRequest.Create(IntegrationConstants.CUSTOM_WEBSERVICE_CREATE_ACCOUNT_URI + accountName) as HttpWebRequest;
            customWebServiceCreateRequest.Method = "GET";
            customWebServiceCreateRequest.ContentType = "application/json";
            customWebServiceCreateRequest.CookieContainer = CreatioAuthentication.AuthCookie;
            customWebServiceCreateRequest.Headers.Add("BPMCSRF", CreatioAuthentication.CsrfToken); 
            Console.WriteLine("Creating account with name: " + accountName);
            using (var response = (HttpWebResponse)customWebServiceCreateRequest.GetResponse())
            {
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                }
            }
            ExecutionTimeLogger.LogEndExecutionTime("CustomWebService account create", iteration);
        }
    }
}
