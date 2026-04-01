using OpenQA.Selenium;
using SeleniumAutomationFramework.Utils;

namespace SeleniumAutomationFramework.Pages;

public abstract class BasePage
{
    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WaitHelper(driver);
        Actions = new ElementActions(driver);
    }

    protected IWebDriver Driver { get; }

    protected WaitHelper Wait { get; }

    protected ElementActions Actions { get; }
}
