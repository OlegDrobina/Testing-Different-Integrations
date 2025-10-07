using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingDifferentIntegrations
{
    internal class ExecutionTimeLogger
    {
        private static string logFilePath = "C:\\For_cases\\IntegrationTests\\ODataLogger";
        private static string logFile = System.IO.Path.Combine(logFilePath, "ExecutionTimeLog.txt");
        private static void EnsureDirectoryAndFileExists()
        {
            if (!System.IO.Directory.Exists(logFilePath))
            {
                System.IO.Directory.CreateDirectory(logFilePath);
            }
            string logFile = System.IO.Path.Combine(logFilePath, "ExecutionTimeLog.txt");
            if (!System.IO.File.Exists(logFile))
            {
                using (var fs = System.IO.File.Create(logFile))
                {
                    Console.WriteLine($"File created: {logFilePath + logFile}");
                }
            }
        }
        public static void LogStartExecutionTime(string operationName, int itterationNumber)
        {
            EnsureDirectoryAndFileExists();
            var currentDateTime = DateTime.Now;
            string logEntry = $"{currentDateTime}: Operation '{operationName}' started execution. Iteration: {itterationNumber}\n";
            System.IO.File.AppendAllText(logFile, logEntry);
        }

        public static void LogStartExecutionTime(string operationName)
        {
            EnsureDirectoryAndFileExists();
            var currentDateTime = DateTime.Now;
            string logEntry = $"{currentDateTime}: Operation '{operationName}' started execution.\n";
            System.IO.File.AppendAllText(logFile, logEntry);
        }

        public static void LogEndExecutionTime(string operationName, int itterationNumber)
        {
            EnsureDirectoryAndFileExists();
            var currentDateTime = DateTime.Now;
            string logEntry = $"{currentDateTime}: Operation '{operationName}' completed execution. Iteration: {itterationNumber}\n";
            System.IO.File.AppendAllText(logFile, logEntry);
        }

        public static void LogEndExecutionTime(string operationName)
        {
            EnsureDirectoryAndFileExists();
            var currentDateTime = DateTime.Now;
            string logEntry = $"{currentDateTime}: Operation '{operationName}' completed execution.\n";
            System.IO.File.AppendAllText(logFile, logEntry);
        }
    }
}
