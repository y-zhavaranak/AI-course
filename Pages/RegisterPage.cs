using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA register page.
/// </summary>
public class RegisterPage(IWebDriver driver) : BasePage(driver)
{
    public enum RegisterElement
    {
        RegisterHeading,
        FirstNameField
    }

    /// <summary>
    /// Checks whether current route is the register page.    /// </summary>
    public bool isOnRegisterPage()
    {
        return isCurrentUrlContaining("/register");
    }

    /// <summary>
    /// Checks whether the first name field is visible.
    /// Checks whether the requested register page element is visible.
    public bool isElementVisible(RegisterElement element)
    {
        return isVisible(getSelectorFor(element));
    }

    private static By getRegisterHeading()
    {
        return SelectorFactory.getByRole("heading", "Register");
    }

    private static By getFirstNameInput()
    {
        return SelectorFactory.getByRole("textbox", "First Name");
    }

    private static By getSelectorFor(RegisterElement element)
    {
        return element switch
        {
            RegisterElement.RegisterHeading => getRegisterHeading(),
            RegisterElement.FirstNameField => getFirstNameInput(),
            _ => throw new ArgumentOutOfRangeException(nameof(element), element, "Unsupported register element.")
        };
    }
}
