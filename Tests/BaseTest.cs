using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomationFramework.Config;
using SeleniumAutomationFramework.Drivers;
using SeleniumAutomationFramework.Utils;

namespace SeleniumAutomationFramework.Tests;

public abstract class BaseTest
{
    private IWebDriver? _driver;

    protected IWebDriver Driver => _driver ?? throw new InvalidOperationException("WebDriver is not initialized.");
    protected TestSettings TestSettings => ConfigurationManager.TestSettings;
    protected CredentialsSettings Credentials => ConfigurationManager.Credentials;
    protected ProductSettings Products => ConfigurationManager.Products;

    [OneTimeSetUp]
    public void GlobalSetup()
    {
        var artifactsRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, TestSettings.ArtifactsRoot);
        FileHelper.EnsureDirectory(artifactsRoot);
        Logger.Initialize(artifactsRoot);
        ReportManager.Initialize(artifactsRoot);
        Logger.Info("Global test setup completed.");
    }

    [SetUp]
    public void Setup()
    {
        _driver = WebDriverFactory.CreateWebDriver();
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(TestSettings.ImplicitWaitInSeconds);
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(TestSettings.PageLoadTimeoutInSeconds);

        ReportManager.CreateTest(TestContext.CurrentContext.Test.Name, TestContext.CurrentContext.Test.FullName);
        Logger.Info($"Starting test '{TestContext.CurrentContext.Test.Name}'.");
        ReportManager.LogInfo($"Starting test in {TestSettings.Environment} on {TestSettings.Browser}.");
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                var artifactsRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, TestSettings.ArtifactsRoot);
                var screenshotPath = _driver is null
                    ? string.Empty
                    : ScreenshotHelper.Capture(_driver, artifactsRoot, TestContext.CurrentContext.Test.Name);
                Logger.Error($"Test failed: {TestContext.CurrentContext.Result.Message}");
                ReportManager.LogFail(TestContext.CurrentContext.Result.Message);
                if (!string.IsNullOrWhiteSpace(screenshotPath))
                {
                    ReportManager.AttachScreenshot(screenshotPath);
                    TestContext.AddTestAttachment(screenshotPath);
                }
            }
            else
            {
                ReportManager.LogPass("Test completed successfully.");
            }
        }
        finally
        {
            _driver?.Quit();
            _driver?.Dispose();
            _driver = null;
            Logger.Info($"Finished test '{TestContext.CurrentContext.Test.Name}'.");
            ReportManager.Flush();
        }
    }
}
