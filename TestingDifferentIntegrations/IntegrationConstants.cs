namespace TestingDifferentIntegrations
{
    internal class IntegrationConstants
    {
        public static string BASE_URI = "http://localhost:1025";
        public static string USERNAME = "Supervisor";
        public static string PASSWORD = "Supervisor";
        public static int ITERATIONS_NUMBER = 1000;
        public static string ENTITY_NAME = "Account";
        public static string AUTH_SERVICE_URI = BASE_URI + @"/ServiceModel/AuthService.svc/Login";
        public static string ODATA_SERVICE_URI = BASE_URI + @"/0/odata/";
        public static string ODATA_SERVICE_ACCOUNT_FILTER_URI_ALL_COLUMNS = ODATA_SERVICE_URI + ENTITY_NAME + "?$filter=UsrInnTestColumn eq '212'";
        public static string ODATA_SERVICE_ACCOUNT_FILTER_URI_ID_COLUMN = ODATA_SERVICE_URI + ENTITY_NAME + "?$select=Id&" + "$filter=UsrInnTestColumn eq '212'";
        public static string ODATA_SERVICE_ACCOUNTS_URI = ODATA_SERVICE_URI + ENTITY_NAME;
        public static string DATASERVICE_URI = BASE_URI + @"/0/DataService/json/SyncReply/";
        public static string DATASERVICE_INSERT_QUERY_URI = DATASERVICE_URI + "InsertQuery";
        public static string CUSTOM_WEBSERVICE_URI = BASE_URI + "/0/rest/UsrTestAccountsCreationService";
        public static string CUSTOM_WEBSERVICE_CREATE_ACCOUNT_URI = CUSTOM_WEBSERVICE_URI + "/CreateAccountByName?Name=";
    }
}
