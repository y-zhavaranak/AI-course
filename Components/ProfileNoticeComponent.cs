using AutomationFramework.Pages;
using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Components;

/// <summary>
/// Represents the guest notice section shown on the DemoQA profile page.
/// </summary>
public class ProfileNoticeComponent(IWebDriver driver) : BasePage(driver)
{
    /// <summary>
    /// Checks if the login link is visible in the notice.
    /// </summary>
    public bool IsLoginLinkVisible()
    {
        return IsVisible(GetLoginLink());
    }

    /// <summary>
    /// Checks if the register link is visible in the notice.
    /// </summary>
    public bool IsRegisterLinkVisible()
    {
        return IsVisible(GetRegisterLink());
    }

    /// <summary>
    /// Opens the login page through the guest notice link.
    /// </summary>
    public void OpenLoginFromNotice()
    {
        Click(GetLoginLink());
    }

    /// <summary>
    /// Opens the register page through the guest notice link.
    /// </summary>
    public void OpenRegisterFromNotice()
    {
        Click(GetRegisterLink());
    }

    private static By GetLoginLink()
    {
        return SelectorFactory.GetByRole("link", "login");
    }

    private static By GetRegisterLink()
    {
        return SelectorFactory.GetByRole("link", "register");
    }
}