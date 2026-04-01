using OpenQA.Selenium;

namespace SeleniumAutomationFramework.Utils;

public static class ScreenshotHelper
{
    public static string Capture(IWebDriver driver, string artifactsRoot, string testName)
    {
        var screenshotsDirectory = FileHelper.EnsureDirectory(artifactsRoot, "Screenshots");
        var sanitizedName = string.Concat(testName.Split(Path.GetInvalidFileNameChars()));
        var fileName = $"{sanitizedName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        var filePath = Path.Combine(screenshotsDirectory, fileName);

        var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        screenshot.SaveAsFile(filePath);
        return filePath;
    }
}
