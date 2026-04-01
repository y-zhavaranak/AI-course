using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA authentication page and related login outcomes.
/// </summary>
public class AuthPage(IWebDriver driver) : BasePage(driver)
{
    /// <summary>
    /// Opens the login page.
    /// </summary>
    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/login");
    }

    /// <summary>
    /// Attempts login with provided credentials.
    /// </summary>
    public void LoginAs(string username, string password)
    {
        Type(GetUsernameInput(), username);
        Type(GetPasswordInput(), password);
        Click(GetLoginButton());
    }

    /// <summary>
    /// Checks whether login form fields are visible.
    /// </summary>
    public bool IsLoginFormVisible()
    {
        return IsVisible(GetUsernameInput()) && IsVisible(GetPasswordInput());
    }

    /// <summary>
    /// Returns authentication error text.
    /// </summary>
    public string GetAuthErrorText()
    {
        return GetText(GetAuthErrorLabel());
    }

    /// <summary>
    /// Checks whether authentication error is visible.
    /// </summary>
    public bool IsAuthErrorVisible()
    {
        return IsVisible(GetAuthErrorLabel());
    }

    /// <summary>
    /// Checks whether user is navigated to profile page.
    /// </summary>
    public bool IsOnProfilePage()
    {
        return IsCurrentUrlContaining("/profile");
    }

    /// <summary>
    /// Checks whether current route is the login page.
    /// </summary>
    public bool IsOnLoginPage()
    {
        return IsCurrentUrlContaining("/login");
    }

    /// <summary>
    /// Opens the Book Store page from authentication page navigation.
    /// </summary>
    public void OpenBookStore()
    {
        Click(GetBookStoreLink());
    }

    private static By GetUsernameInput()
    {
        return SelectorFactory.GetByRole("textbox", "UserName");
    }

    private static By GetPasswordInput()
    {
        return SelectorFactory.GetByRole("textbox", "Password");
    }

    private static By GetLoginButton()
    {
        return SelectorFactory.GetByRole("button", "Login");
    }

    private static By GetBookStoreLink()
    {
        return SelectorFactory.GetByRole("link", "Book Store");
    }

    private static By GetAuthErrorLabel()
    {
        return By.Id("name");
    }
}