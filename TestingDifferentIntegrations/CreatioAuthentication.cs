using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Net.Http.Headers;

namespace TestingDifferentIntegrations
{
    internal class CreatioAuthentication
    {
        private static ResponseStatus? status = null;
        public static CookieContainer AuthCookie = new CookieContainer();
        public static string CsrfToken = "";
        public static bool TryLogin(string userName, string userPassword)
        {
            var authRequest = WebRequest.Create(IntegrationConstants.AUTH_SERVICE_URI) as HttpWebRequest;
            authRequest.Method = "POST";
            authRequest.ContentType = "application/json";
            authRequest.CookieContainer = AuthCookie;
            using (var requestStream = authRequest.GetRequestStream())
            {
                using (var writer = new StreamWriter(requestStream))
                {
                    writer.Write(@"{""UserName"":""" + userName + @""",""UserPassword"":""" + userPassword + @"""}");
                }
            }
            using (var response = (HttpWebResponse)authRequest.GetResponse())
            {
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();
                    status = JsonSerializer.Deserialize<ResponseStatus>(responseText);
                }
            }
            if (status != null)
            {
                Console.WriteLine(status.Message);
                if (status.Code == 0)
                {
                    if (String.IsNullOrEmpty(CsrfToken))
                    {
                        GetCsrfTokenFromCookies();
                    }
                    return true;
                }
            }
            
            return false;
        }

        private static void GetCsrfTokenFromCookies()
        {
            foreach (Cookie cookie in AuthCookie.GetCookies(new Uri(IntegrationConstants.BASE_URI)))
            {
                if (cookie.Name == "BPMCSRF")
                {
                    CsrfToken = cookie.Value;
                    break;
                }
            }
        }
    }

    internal class ResponseStatus
    {
        public int Code { get; set; }
        public string? Message { get; set; }
        public object? Exception { get; set; }
        public object? PasswordChangeUrl { get; set; }
        public object? RedirectUrl { get; set; }
    }
}
