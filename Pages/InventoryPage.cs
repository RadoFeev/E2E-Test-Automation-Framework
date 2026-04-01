using OpenQA.Selenium;

namespace SeleniumAutomationFramework.Pages;

public class InventoryPage : BasePage
{
    private readonly By _inventoryContainer = By.Id("inventory_container");
    private readonly By _shoppingCartBadge = By.CssSelector(".shopping_cart_badge");
    private readonly By _shoppingCartLink = By.CssSelector(".shopping_cart_link");

    public InventoryPage(IWebDriver driver) : base(driver)
    {
    }

    public bool IsLoaded()
    {
        return Actions.IsDisplayed(_inventoryContainer);
    }

    public void AddProductToCart(string productName)
    {
        Wait.WaitForElementVisible(_inventoryContainer);
        var addToCartButton = By.Id($"add-to-cart-{NormalizeProductName(productName)}");
        Actions.Click(addToCartButton);
        Wait.WaitForElementVisible(_shoppingCartBadge);
    }

    public int GetCartItemCount()
    {
        return Actions.IsDisplayed(_shoppingCartBadge)
            ? int.Parse(Actions.GetText(_shoppingCartBadge))
            : 0;
    }

    public void OpenCart()
    {
        Actions.Click(_shoppingCartLink);
    }

    private static string NormalizeProductName(string productName)
    {
        return productName.Trim().ToLowerInvariant().Replace(" ", "-");
    }
}
