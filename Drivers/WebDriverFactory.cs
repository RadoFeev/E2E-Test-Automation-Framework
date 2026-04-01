using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAutomationFramework.Config;
using System.Diagnostics;

namespace SeleniumAutomationFramework.Drivers;

public static class WebDriverFactory
{
    public static IWebDriver CreateWebDriver()
    {
        var settings = ConfigurationManager.TestSettings;
        return settings.Browser.ToLowerInvariant() switch
        {
            "chrome" => CreateChromeDriver(settings.Headless),
            _ => throw new NotSupportedException($"Browser '{settings.Browser}' is not supported.")
        };
    }

    private static IWebDriver CreateChromeDriver(bool headless)
    {
        var chromeUserDataDirectory = CreateChromeUserDataDirectory();
        var localChromePath = GetLocalChromePath();
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--no-first-run");
        options.AddArgument("--no-default-browser-check");
        options.AddArgument("--disable-background-networking");
        options.AddArgument("--disable-crash-reporter");
        options.AddArgument("--disable-breakpad");
        options.AddArgument("--disable-features=RendererCodeIntegrity");
        options.AddArgument("--user-data-dir=" + chromeUserDataDirectory);

        if (!string.IsNullOrWhiteSpace(localChromePath))
        {
            options.BinaryLocation = localChromePath;
        }

        if (headless)
        {
            options.AddArgument("--headless");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
        }

        var service = CreateChromeDriverService(localChromePath);
        service.HideCommandPromptWindow = true;
        service.EnableVerboseLogging = true;
        return new ChromeDriver(service, options);
    }

    private static string CreateChromeUserDataDirectory()
    {
        var rootDirectory = Path.Combine(AppContext.BaseDirectory, "Reports", "ChromeProfiles");
        Directory.CreateDirectory(rootDirectory);

        var profileDirectory = Path.Combine(rootDirectory, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(profileDirectory);
        return profileDirectory;
    }

    private static string GetLocalChromePath()
    {
        var possiblePaths = new[]
        {
            @"C:\Program Files\Google\Chrome\Application\chrome.exe",
            @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google", "Chrome", "Application", "chrome.exe")
        };

        return possiblePaths.FirstOrDefault(File.Exists) ?? string.Empty;
    }

    private static ChromeDriverService CreateChromeDriverService(string localChromePath)
    {
        if (!string.IsNullOrWhiteSpace(localChromePath))
        {
            var chromeVersion = FileVersionInfo.GetVersionInfo(localChromePath).ProductVersion ?? string.Empty;
            var driverDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".cache",
                "selenium",
                "chromedriver",
                "win64",
                chromeVersion);

            if (File.Exists(Path.Combine(driverDirectory, "chromedriver.exe")))
            {
                return ChromeDriverService.CreateDefaultService(driverDirectory);
            }
        }

        return ChromeDriverService.CreateDefaultService();
    }
}
