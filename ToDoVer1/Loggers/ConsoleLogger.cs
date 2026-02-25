

namespace ConsoleApp1.Loggers
{
    public class ConsoleLogger : ILogger
    {
        public void LogInfo(string message)
        {
            Console.WriteLine($"[INFO]: {message}");
        }

        public void LogError(string message)
        {
            Console.WriteLine($"[ERROR]: {message}");
        }
    }

}
