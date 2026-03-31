using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents a simple generic home page.
/// </summary>
public class HomePage(IWebDriver driver) : BasePage(driver)
{
    /// <summary>
    /// Opens a home page using base URL.
    /// </summary>
    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl);
    }

    /// <summary>
    /// Returns current page title.
    /// </summary>
    public string GetPageTitle()
    {
        return Driver.Title;
    }
}