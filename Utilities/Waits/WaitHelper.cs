using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationFramework.Utilities.Waits;

/// <summary>
/// Wraps explicit wait operations for web elements.
/// </summary>
public class WaitHelper
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    /// <summary>
    /// Initializes wait helper with a driver and timeout.
    /// </summary>
    public WaitHelper(IWebDriver webDriver, int explicitWaitSeconds)
    {
        _driver = webDriver;
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(explicitWaitSeconds));
    }

    /// <summary>
    /// Waits until an element is visible and returns it.
    /// </summary>
    public IWebElement WaitForVisible(By by)
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(by));
    }

    /// <summary>
    /// Waits until an element is clickable and returns it.
    /// </summary>
    public IWebElement WaitForClickable(By by)
    {
        return _wait.Until(ExpectedConditions.ElementToBeClickable(by));
    }
}