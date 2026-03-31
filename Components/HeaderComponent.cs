using AutomationFramework.Utilities.Waits;
using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Components;

/// <summary>
/// Represents a generic page header component.
/// </summary>
public class HeaderComponent
{
    private readonly WaitHelper wait;

    private readonly By headingLocator = SelectorFactory.getByRole("heading", "Dashboard");

    /// <summary>
    /// Initializes header component dependencies.
    /// </summary>
    public HeaderComponent(IWebDriver driver, int explicitWaitSeconds)
    {
        wait = new WaitHelper(driver, explicitWaitSeconds);
    }

    /// <summary>
    /// Gets heading text from the header area.
    /// </summary>
    public string getHeadingText()
    {
        return wait.waitForVisible(headingLocator).Text;
    }
}
