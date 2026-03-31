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
    public void open(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/login");
    }

    /// <summary>
    /// Performs login with provided credentials.
    /// </summary>
    public void loginAs(string username, string password)
    {
        type(getUsernameInput(), username);
        type(getPasswordInput(), password);
        click(getLoginButton());
    }

    /// <summary>
    /// Checks if the login form is visible.
    /// </summary>
    public bool isLoginFormVisible()
    {
        return isVisible(getUsernameInput()) && isVisible(getPasswordInput());
    }

    /// <summary>
    /// Checks whether current route is the login page.
    /// </summary>
    public bool isOnLoginPage()
    {
        return isCurrentUrlContaining("/login");
    }

    /// <summary>
    /// Opens the Book Store page from login page navigation.
    /// </summary>
    public void openBookStore()
    {
        click(getBookStoreLink());
    }

    private static By getUsernameInput()
    {
        return SelectorFactory.getByRole("textbox", "UserName");
    }

    private static By getPasswordInput()
    {
        return SelectorFactory.getByRole("textbox", "Password");
    }

    private static By getLoginButton()
    {
        return SelectorFactory.getByRole("button", "Login");
    }

    private static By getBookStoreLink()
    {
        return SelectorFactory.getByRole("link", "Book Store");
    }
}
