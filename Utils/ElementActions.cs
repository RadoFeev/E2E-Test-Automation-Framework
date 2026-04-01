using OpenQA.Selenium;

namespace SeleniumAutomationFramework.Utils;

public class ElementActions
{
    private readonly IWebDriver _driver;
    private readonly WaitHelper _waitHelper;

    public ElementActions(IWebDriver driver)
    {
        _driver = driver;
        _waitHelper = new WaitHelper(driver);
    }

    public void Click(By locator)
    {
        _waitHelper.WaitForElementClickable(locator).Click();
    }

    public void EnterText(By locator, string text)
    {
        var element = _waitHelper.WaitForElementVisible(locator);
        element.Clear();
        element.SendKeys(text);
    }

    public string GetText(By locator)
    {
        return _waitHelper.WaitForElementVisible(locator).Text.Trim();
    }

    public bool IsDisplayed(By locator)
    {
        try
        {
            return _waitHelper.WaitForElementVisible(locator).Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public void NavigateTo(string url)
    {
        _driver.Navigate().GoToUrl(url);
    }
}
