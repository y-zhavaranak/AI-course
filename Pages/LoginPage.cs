using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA login page.
/// </summary>
public class LoginPage(IWebDriver driver) : BasePage(driver)
{
    /// <summary>
    /// Opens the login page.
    /// </summary>
    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/login");
    }

    /// <summary>
    /// Performs login with provided credentials.
    /// </summary>
    public void LoginAs(string username, string password)
    {
        Type(GetUsernameInput(), username);
        Type(GetPasswordInput(), password);
        Click(GetLoginButton());
    }

    /// <summary>
    /// Checks if the login form is visible.
    /// </summary>
    public bool IsLoginFormVisible()
    {
        return IsVisible(GetUsernameInput()) && IsVisible(GetPasswordInput());
    }

    /// <summary>
    /// Checks whether current route is the login page.
    /// </summary>
    public bool IsOnLoginPage()
    {
        return IsCurrentUrlContaining("/login");
    }

    /// <summary>
    /// Opens the Book Store page from login page navigation.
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
}