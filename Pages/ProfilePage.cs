using AutomationFramework.Utilities.Selectors;
using AutomationFramework.Components;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA Book Store profile page.
/// </summary>
public class ProfilePage(IWebDriver driver) : BasePage(driver)
{
    private readonly ProfileNoticeComponent _profileNotice = new(driver);

    /// <summary>
    /// Opens the DemoQA profile page.
    /// </summary>
    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/profile");
    }

    /// <summary>
    /// Checks whether the Profile navigation link is visible.
    /// </summary>
    public bool IsProfileNavigationLinkVisible()
    {
        return IsVisible(GetProfileNavigationLink());
    }

    /// <summary>
    /// Checks whether login link is visible in guest notice.
    /// </summary>
    public bool IsLoginLinkVisible()
    {
        return _profileNotice.IsLoginLinkVisible();
    }

    /// <summary>
    /// Checks whether register link is visible in guest notice.
    /// </summary>
    public bool IsRegisterLinkVisible()
    {
        return _profileNotice.IsRegisterLinkVisible();
    }

    /// <summary>
    /// Navigates from profile notice to login page.
    /// </summary>
    public void OpenLoginFromNotice()
    {
        _profileNotice.OpenLoginFromNotice();
    }

    /// <summary>
    /// Navigates from profile notice to register page.
    /// </summary>
    public void OpenRegisterFromNotice()
    {
        _profileNotice.OpenRegisterFromNotice();
    }

    private static By GetProfileNavigationLink()
    {
        return SelectorFactory.GetByRole("link", "Profile");
    }
}