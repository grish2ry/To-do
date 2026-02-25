namespace ConsoleApp1.Loggers
{
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message);
    }
}