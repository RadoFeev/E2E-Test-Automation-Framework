using NUnit.Framework;
using SeleniumAutomationFramework.Pages;
using SeleniumAutomationFramework.Utils;

namespace SeleniumAutomationFramework.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ECommerceTests : BaseTest
{
    [Test]
    [RetryOnFailure]
    public void User_Should_AddProductToCart_And_VerifyIt()
    {
        var loginPage = new LoginPage(Driver);
        var inventoryPage = new InventoryPage(Driver);
        var cartPage = new CartPage(Driver);

        loginPage.Open(TestSettings.BaseUrl);
        loginPage.Login(Credentials.ValidUsername, Credentials.ValidPassword);
        inventoryPage.AddProductToCart(Products.Backpack);

        Assert.That(inventoryPage.GetCartItemCount(), Is.EqualTo(1), "Cart badge should show one item.");

        inventoryPage.OpenCart();

        Assert.That(cartPage.IsProductInCart(Products.Backpack), Is.True, "Selected product should be present in the cart.");
    }

    [Test]
    [RetryOnFailure]
    public void Cart_Should_NotContain_ProductThatWasNotAdded()
    {
        var loginPage = new LoginPage(Driver);
        var inventoryPage = new InventoryPage(Driver);
        var cartPage = new CartPage(Driver);

        loginPage.Open(TestSettings.BaseUrl);
        loginPage.Login(Credentials.ValidUsername, Credentials.ValidPassword);
        inventoryPage.OpenCart();

        Assert.That(cartPage.IsProductInCart(Products.BikeLight), Is.False, "Cart should not contain products that were not added.");
    }
}
