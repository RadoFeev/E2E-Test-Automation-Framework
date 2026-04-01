using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumAutomationFramework.Config;
using SeleniumExtras.WaitHelpers;

namespace SeleniumAutomationFramework.Utils;

public class WaitHelper
{
    private readonly WebDriverWait _wait;

    public WaitHelper(IWebDriver driver)
    {
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(ConfigurationManager.TestSettings.ExplicitWaitInSeconds))
        {
            PollingInterval = TimeSpan.FromMilliseconds(250)
        };
        _wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    public IWebElement WaitForElementVisible(By locator)
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }

    public IWebElement WaitForElementClickable(By locator)
    {
        return _wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }

    public bool WaitForUrlToContain(string partialUrl)
    {
        return _wait.Until(driver => driver.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));
    }

    public bool WaitForText(By locator, string expectedText)
    {
        return _wait.Until(driver => driver.FindElement(locator).Text.Contains(expectedText, StringComparison.OrdinalIgnoreCase));
    }

    public bool WaitForElementToDisappear(By locator)
    {
        return _wait.Until(ExpectedConditions.InvisibilityOfElementLocated(locator));
    }
}
