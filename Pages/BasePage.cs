using AutomationFramework.Utilities.Configuration;
using AutomationFramework.Utilities.Waits;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Provides shared page behaviors for page objects.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WaitHelper Wait;

    /// <summary>
    /// Initializes the base page with required browser services.
    /// </summary>
    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WaitHelper(driver, ConfigurationManager.Settings.ExplicitWaitSeconds);
    }

    /// <summary>
    /// Clicks a visible and clickable element.
    /// </summary>
    protected void click(By by)
    {
        var element = Wait.waitForClickable(by);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', inline: 'nearest'});", element);

        try
        {
            element.Click();
        }
        catch (ElementClickInterceptedException)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", element);
        }
    }

    /// <summary>
    /// Enters text into a visible input element.
    /// </summary>
    protected void type(By by, string text)
    {
        var element = Wait.waitForVisible(by);
        element.Clear();
        element.SendKeys(text);
    }

    /// <summary>
    /// Checks whether a visible element can be found.
    /// </summary>
    protected bool isVisible(By by)
    {
        try
        {
            Wait.waitForVisible(by);
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Gets text of a visible element.
    /// </summary>
    protected string getText(By by)
    {
        return Wait.waitForVisible(by).Text;
    }

    /// <summary>
    /// Gets an attribute value of a visible element.
    /// </summary>
    protected string getAttribute(By by, string attributeName)
    {
        return Wait.waitForVisible(by).GetAttribute(attributeName) ?? string.Empty;
    }

    /// <summary>
    /// Checks whether current browser URL contains expected path segment.
    /// </summary>
    protected bool isCurrentUrlContaining(string expectedPathSegment)
    {
        return Driver.Url.Contains(expectedPathSegment, StringComparison.OrdinalIgnoreCase);
    }
}
