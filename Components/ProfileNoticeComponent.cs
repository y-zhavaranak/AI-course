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
    public bool isLoginLinkVisible()
    {
        return isVisible(getLoginLink());
    }

    /// <summary>
    /// Checks if the register link is visible in the notice.
    /// </summary>
    public bool isRegisterLinkVisible()
    {
        return isVisible(getRegisterLink());
    }

    /// <summary>
    /// Opens the login page through the guest notice link.
    /// </summary>
    public void openLoginFromNotice()
    {
        click(getLoginLink());
    }

    /// <summary>
    /// Opens the register page through the guest notice link.
    /// </summary>
    public void openRegisterFromNotice()
    {
        click(getRegisterLink());
    }

    private static By getLoginLink()
    {
        return SelectorFactory.getByRole("link", "login");
    }

    private static By getRegisterLink()
    {
        return SelectorFactory.getByRole("link", "register");
    }
}
