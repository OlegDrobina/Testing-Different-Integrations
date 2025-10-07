namespace TestingDifferentIntegrations
{
    internal class Program
    {
        static void Main()
        {
            bool loginResult = CreatioAuthentication.TryLogin(IntegrationConstants.USERNAME, IntegrationConstants.PASSWORD);
            if (loginResult)
            {
                Console.WriteLine("Login successful.");
            }
            else
            {
                Console.WriteLine("Login failed.");
            }
            ExecutionTimeLogger.LogStartExecutionTime("Parallel logic execution");
            Parallel.For(0, 10, i =>
            {
                Console.WriteLine($"Parallel iteration {i} on thread {Thread.CurrentThread.ManagedThreadId}");
                DoWork(i);
            });
            static void DoWork(int index)
            {
                for (int i = 0; i < IntegrationConstants.ITERATIONS_NUMBER; i++) 
                {
                    GETRequestDBLoad.ExecuteODataGetRequest();
                }
                Console.WriteLine($"Work {index} finished.");
            }
            /*
            //OData test
            for (int i = 0; i < IntegrationConstants.ITERATIONS_NUMBER; i++) 
            {
                ODataIntegration.ExecuteODataPostRequest(i);
            }

            //DataService test
            for (int i = 0; i < IntegrationConstants.ITERATIONS_NUMBER; i++)
            {
                DataServiceIntegration.ExecuteDataServiceInsertQuery(i);
            }
            
            //Custom WebService test
            for (int i = 0; i < IntegrationConstants.ITERATIONS_NUMBER; i++)
            {
                CustomWebServiceAccountCreate.ExecuteCustomWebServiceAccountCreate(i);
            }
            */
            ExecutionTimeLogger.LogEndExecutionTime("Parallel logic execution");
            Console.WriteLine("Operation is finished!");
            Console.ReadKey();
        }
    }
}