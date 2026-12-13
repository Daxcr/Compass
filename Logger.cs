namespace Compass;

public static class Logger
{
    public enum LogType { INFO, WARN, ERR }

    public static void Log(string module, LogType logType, string message) =>
        Console.WriteLine($"[{logType}] [{module}] {message}");
}
