namespace SeleniumAutomationFramework.Config;

public class TestSettings
{
    public string Environment { get; set; } = "QA";

    public string BaseUrl { get; set; } = string.Empty;

    public string Browser { get; set; } = "Chrome";

    public bool Headless { get; set; }

    public int ImplicitWaitInSeconds { get; set; } = 5;

    public int ExplicitWaitInSeconds { get; set; } = 15;

    public int PageLoadTimeoutInSeconds { get; set; } = 60;

    public int RetryCount { get; set; } = 2;

    public string ArtifactsRoot { get; set; } = "Reports";
}
