using NUnit.Framework;
using SeleniumAutomationFramework.Pages;
using SeleniumAutomationFramework.Utils;

namespace SeleniumAutomationFramework.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class LoginTests : BaseTest
{
    [Test]
    [RetryOnFailure]
    public void ValidUser_Should_LoginSuccessfully()
    {
        var loginPage = new LoginPage(Driver);
        var inventoryPage = new InventoryPage(Driver);

        loginPage.Open(TestSettings.BaseUrl);
        loginPage.Login(Credentials.ValidUsername, Credentials.ValidPassword);

        Assert.That(inventoryPage.IsLoaded(), Is.True, "Inventory page should be visible after successful login.");
    }

    [Test]
    [RetryOnFailure]
    public void InvalidUser_Should_SeeErrorMessage()
    {
        var loginPage = new LoginPage(Driver);

        loginPage.Open(TestSettings.BaseUrl);
        loginPage.Login(Credentials.InvalidUsername, Credentials.InvalidPassword);

        Assert.That(loginPage.IsErrorMessageDisplayed(), Is.True, "Error message should be shown for invalid credentials.");
        Assert.That(loginPage.GetErrorMessage(), Does.Contain("Username and password do not match"));
    }

    [Test]
    [RetryOnFailure]
    public void LockedOutUser_Should_Not_BeAbleToLogin()
    {
        var loginPage = new LoginPage(Driver);

        loginPage.Open(TestSettings.BaseUrl);
        loginPage.Login(Credentials.LockedOutUsername, Credentials.ValidPassword);

        Assert.That(loginPage.IsErrorMessageDisplayed(), Is.True, "Locked out error should be shown.");
        Assert.That(loginPage.GetErrorMessage(), Does.Contain("Sorry, this user has been locked out"));
    }

    [Test]
    [RetryOnFailure]
    public void EmptyCredentials_Should_ShowValidationMessage()
    {
        var loginPage = new LoginPage(Driver);

        loginPage.Open(TestSettings.BaseUrl);
        loginPage.Login(string.Empty, string.Empty);

        Assert.That(loginPage.IsErrorMessageDisplayed(), Is.True, "Validation message should be shown for empty credentials.");
        Assert.That(loginPage.GetErrorMessage(), Does.Contain("Username is required"));
    }
}
