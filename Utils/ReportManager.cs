using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace SeleniumAutomationFramework.Utils;

public static class ReportManager
{
    private static readonly object SyncLock = new();
    private static readonly ThreadLocal<ExtentTest?> CurrentTest = new();
    private static ExtentReports? _extentReports;
    private static string _reportPath = string.Empty;

    public static void Initialize(string artifactsRoot)
    {
        if (_extentReports is not null)
        {
            return;
        }

        lock (SyncLock)
        {
            if (_extentReports is not null)
            {
                return;
            }

            var reportDirectory = FileHelper.EnsureDirectory(artifactsRoot, "Extent");
            _reportPath = Path.Combine(reportDirectory, $"ExtentReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

            var sparkReporter = new ExtentSparkReporter(_reportPath);
            sparkReporter.Config.DocumentTitle = "Selenium Automation Report";
            sparkReporter.Config.ReportName = "E2E Regression Execution";

            _extentReports = new ExtentReports();
            _extentReports.AttachReporter(sparkReporter);
            _extentReports.AddSystemInfo("Framework", ".NET + Selenium");
            _extentReports.AddSystemInfo("Environment", Config.ConfigurationManager.TestSettings.Environment);
            _extentReports.AddSystemInfo("Browser", Config.ConfigurationManager.TestSettings.Browser);
        }
    }

    public static void CreateTest(string testName, string description)
    {
        if (_extentReports is null)
        {
            throw new InvalidOperationException("ReportManager is not initialized.");
        }

        CurrentTest.Value = _extentReports.CreateTest(testName, description);
    }

    public static void LogInfo(string message) => CurrentTest.Value?.Info(message);

    public static void LogPass(string message) => CurrentTest.Value?.Pass(message);

    public static void LogFail(string message) => CurrentTest.Value?.Fail(message);

    public static void AttachScreenshot(string filePath)
    {
        CurrentTest.Value?.AddScreenCaptureFromPath(filePath);
    }

    public static void Flush()
    {
        lock (SyncLock)
        {
            _extentReports?.Flush();
        }
    }

    public static string GetReportPath() => _reportPath;
}
