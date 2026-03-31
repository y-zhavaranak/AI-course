using AutomationFramework.Utilities.Selectors;
using AutomationFramework.Components;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA Book Store profile page.
/// </summary>
public class ProfilePage(IWebDriver driver) : BasePage(driver)
{
    private readonly ProfileNoticeComponent profileNotice = new(driver);

    /// <summary>
    /// Opens the DemoQA profile page.
    /// </summary>
    public void open(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/profile");
    }

    /// <summary>
    /// Checks whether the Profile navigation link is visible.
    /// </summary>
    public bool isProfileNavigationLinkVisible()
    {
        return isVisible(getProfileNavigationLink());
    }

    /// <summary>
    /// Checks whether login link is visible in guest notice.
    /// </summary>
    public bool isLoginLinkVisible()
    {
        return profileNotice.isLoginLinkVisible();
    }

    /// <summary>
    /// Checks whether register link is visible in guest notice.
    /// </summary>
    public bool isRegisterLinkVisible()
    {
        return profileNotice.isRegisterLinkVisible();
    }

    /// <summary>
    /// Navigates from profile notice to login page.
    /// </summary>
    public void openLoginFromNotice()
    {
        profileNotice.openLoginFromNotice();
    }

    /// <summary>
    /// Navigates from profile notice to register page.
    /// </summary>
    public void openRegisterFromNotice()
    {
        profileNotice.openRegisterFromNotice();
    }

    private static By getProfileNavigationLink()
    {
        return SelectorFactory.getByRole("link", "Profile");
    }
}
