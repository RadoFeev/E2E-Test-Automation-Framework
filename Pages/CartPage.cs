using OpenQA.Selenium;

namespace SeleniumAutomationFramework.Pages;

public class CartPage : BasePage
{
    public CartPage(IWebDriver driver) : base(driver)
    {
    }

    public bool IsProductInCart(string productName)
    {
        var productNameLocator = By.XPath($"//div[@class='inventory_item_name' and text()=\"{productName}\"]");
        return Actions.IsDisplayed(productNameLocator);
    }
}
