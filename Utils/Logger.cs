using NUnit.Framework;

namespace SeleniumAutomationFramework.Utils;

public static class Logger
{
    private static readonly object SyncLock = new();
    private static string _logFilePath = string.Empty;

    public static void Initialize(string artifactsRoot)
    {
        var logsDirectory = FileHelper.EnsureDirectory(artifactsRoot, "Logs");
        _logFilePath = Path.Combine(logsDirectory, $"execution_{DateTime.Now:yyyyMMdd_HHmmss}.log");
    }

    public static void Info(string message) => Write("INFO", message);

    public static void Error(string message) => Write("ERROR", message);

    private static void Write(string level, string message)
    {
        if (string.IsNullOrWhiteSpace(_logFilePath))
        {
            return;
        }

        var line = $"{DateTime.Now:O} [{level}] {message}";

        lock (SyncLock)
        {
            File.AppendAllLines(_logFilePath, new[] { line });
        }

        TestContext.Progress.WriteLine(line);
    }
}
