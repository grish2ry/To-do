namespace ConsoleApp1.Loggers
{
    public class FileLogger : ILogger
    {
        private readonly string _logPath;

        public FileLogger(string path = "Log.txt")
        {
            _logPath = path;
        }

        public void LogInfo(string message)
        {
            using(var writer = new StreamWriter(_logPath, true))
            {
                writer.WriteLine($"[INFO]: {message}");
            }
        }

        public void LogError(string message)
        {
            using(var writer = new StreamWriter(_logPath, true))
            {
                writer.WriteLine($"[ERROR]: {message}");
            }
        }


    }
}