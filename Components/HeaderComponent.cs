using AutomationFramework.Utilities.Waits;
using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Components;

/// <summary>
/// Represents a generic page header component.
/// </summary>
public class HeaderComponent
{
    private readonly WaitHelper _wait;

    private readonly By _headingLocator = SelectorFactory.GetByRole("heading", "Dashboard");

    /// <summary>
    /// Initializes header component dependencies.
    /// </summary>
    public HeaderComponent(IWebDriver driver, int explicitWaitSeconds)
    {
        _wait = new WaitHelper(driver, explicitWaitSeconds);
    }

    /// <summary>
    /// Gets heading text from the header area.
    /// </summary>
    public string GetHeadingText()
    {
        return _wait.WaitForVisible(_headingLocator).Text;
    }
}