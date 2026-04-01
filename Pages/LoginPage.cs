using OpenQA.Selenium;

namespace SeleniumAutomationFramework.Pages;

public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.Id("user-name");
    private readonly By _passwordInput = By.Id("password");
    private readonly By _loginButton = By.Id("login-button");
    private readonly By _errorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open(string url)
    {
        Actions.NavigateTo(url);
    }

    public void Login(string username, string password)
    {
        Actions.EnterText(_usernameInput, username);
        Actions.EnterText(_passwordInput, password);
        Actions.Click(_loginButton);
    }

    public string GetErrorMessage()
    {
        return Actions.GetText(_errorMessage);
    }

    public bool IsErrorMessageDisplayed()
    {
        return Actions.IsDisplayed(_errorMessage);
    }
}
