namespace CBCFLOS_Backend.Brokers.Loggings
{
    public interface ILoggingBroker
    {
        void LogInformation(string message, string actionName, string controllerName, string userId);
        void LogTrace(string message, string actionName, string controllerName, string userId);
        void LogDebug(string message, string actionName, string controllerName, string userId);
        void LogWarning(string message, string actionName, string controllerName, string userId);
        void LogError(Exception exception, string actionName, string controllerName, string userId);
        void LogCritical(Exception exception, string actionName, string controllerName, string userId);
    }
}
