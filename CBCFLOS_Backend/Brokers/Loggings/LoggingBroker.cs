using Microsoft.AspNetCore.Mvc;

namespace CBCFLOS_Backend.Brokers.Loggings
{
    public class LoggingBroker : ILoggingBroker
    {
        private readonly string logBaseDirectory = @"C:\KYC_Logs"; // Logs folder in C:\

        public LoggingBroker()
        {
            if (!Directory.Exists(logBaseDirectory))
            {
                Directory.CreateDirectory(logBaseDirectory);
            }
        }

        private void WriteLog(string level, string message, Exception exception, string actionName, string controllerName, string userId)
        {
            string dateFolder = DateTime.Now.ToString("yyyy-MM-dd"); 
            string logDirectory = Path.Combine(logBaseDirectory, dateFolder);

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            string logFilePath = Path.Combine(logDirectory, $"{userId}.log");

            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {level} | UserID: {userId} | Controller: {controllerName} | Action: {actionName} | {message}");
                if (exception != null)
                {
                    writer.WriteLine($"Exception: {exception}");
                }
                writer.WriteLine(new string('-', 150));
            }
        }

        public void LogInformation(string message, string actionName, string controllerName, string userId) 
        {
           
            WriteLog("INFO", message, null, actionName, controllerName, userId);
        }
        public void LogTrace(string message, string actionName, string controllerName, string userId) 
        {
            WriteLog("TRACE", message, null, actionName, controllerName, userId);
        } 
        public void LogDebug(string message, string actionName, string controllerName, string userId)
        {
            WriteLog("DEBUG", message, null, actionName, controllerName, userId);
        }
        public void LogWarning(string message, string actionName, string controllerName, string userId)
        {
            WriteLog("WARNING", message, null, actionName, controllerName, userId);
        }
        public void LogError(Exception exception, string actionName, string controllerName, string userId)
        {
            WriteLog("ERROR", exception.Message, exception, actionName, controllerName, userId);
        }
        public void LogCritical(Exception exception, string actionName, string controllerName, string userId)
        {
            WriteLog("CRITICAL", exception.Message, exception, actionName, controllerName, userId);
        }

    }
}
