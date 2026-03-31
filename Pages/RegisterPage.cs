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
    /// Checks whether current route is the register page.
    /// </summary>
    public bool IsOnRegisterPage()
    {
        return IsCurrentUrlContaining("/register");
    }

    /// <summary>
    /// Checks whether the requested register page element is visible.
    /// </summary>
    public bool IsElementVisible(RegisterElement element)
    {
        return IsVisible(GetSelectorFor(element));
    }

    private static By GetRegisterHeading()
    {
        return SelectorFactory.GetByRole("heading", "Register");
    }

    private static By GetFirstNameInput()
    {
        return SelectorFactory.GetByRole("textbox", "First Name");
    }

    private static By GetSelectorFor(RegisterElement element)
    {
        return element switch
        {
            RegisterElement.RegisterHeading => GetRegisterHeading(),
            RegisterElement.FirstNameField => GetFirstNameInput(),
            _ => throw new ArgumentOutOfRangeException(nameof(element), element, "Unsupported register element.")
        };
    }
}