using OpenQA.Selenium;

namespace AutomationFramework.Utilities.Driver;

public static class DriverManager
{
    private static readonly ThreadLocal<IWebDriver?> _driver = new();

    public static IWebDriver CurrentDriver => _driver.Value
                                              ?? throw new InvalidOperationException("WebDriver has not been initialized.");

    public static void SetDriver(IWebDriver webDriver)
    {
        _driver.Value = webDriver;
    }

    public static void QuitDriver()
    {
        if (_driver.Value is null)
        {
            return;
        }

        _driver.Value.Quit();
        _driver.Value.Dispose();
        _driver.Value = null;
    }
}