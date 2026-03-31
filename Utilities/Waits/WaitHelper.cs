using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationFramework.Utilities.Waits;

/// <summary>
/// Wraps explicit wait operations for web elements.
/// </summary>
public class WaitHelper
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    /// <summary>
    /// Initializes wait helper with a driver and timeout.
    /// </summary>
    public WaitHelper(IWebDriver webDriver, int explicitWaitSeconds)
    {
        driver = webDriver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(explicitWaitSeconds));
    }

    /// <summary>
    /// Waits until an element is visible and returns it.
    /// </summary>
    public IWebElement waitForVisible(By by)
    {
        return wait.Until(ExpectedConditions.ElementIsVisible(by));
    }

    /// <summary>
    /// Waits until an element is clickable and returns it.
    /// </summary>
    public IWebElement waitForClickable(By by)
    {
        return wait.Until(ExpectedConditions.ElementToBeClickable(by));
    }
}
