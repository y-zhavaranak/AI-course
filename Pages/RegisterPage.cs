using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA register page.
/// </summary>
public class RegisterPage(IWebDriver driver) : BasePage(driver)
{
    /// <summary>
    /// Checks whether current route is the register page.
    /// </summary>
    public bool isOnRegisterPage()
    {
        return isCurrentUrlContaining("/register");
    }

    /// <summary>
    /// Checks whether the Register heading is visible.
    /// </summary>
    public bool isRegisterHeadingVisible()
    {
        return isVisible(getRegisterHeading());
    }

    /// <summary>
    /// Checks whether the first name field is visible.
    /// </summary>
    public bool isFirstNameFieldVisible()
    {
        return isVisible(getFirstNameInput());
    }

    private static By getRegisterHeading()
    {
        return SelectorFactory.getByRole("heading", "Register");
    }

    private static By getFirstNameInput()
    {
        return SelectorFactory.getByRole("textbox", "First Name");
    }
}
