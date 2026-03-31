using AutomationFramework.Pages;
using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Components;

/// <summary>
/// Represents the left navigation menu in authenticated OrangeHRM pages.
/// </summary>
public class SideMenuComponent(IWebDriver driver) : BasePage(driver)
{
    /// <summary>
    /// Opens the My Info profile section.
    /// </summary>
    public void openMyInfo()
    {
        click(getMyInfoLink());
    }

    private static By getMyInfoLink()
    {
        return SelectorFactory.getByRole("link", "My Info");
    }
}
