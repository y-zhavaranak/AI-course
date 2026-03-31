using OpenQA.Selenium;

namespace AutomationFramework.Utilities.Driver;

public static class DriverManager
{
    private static readonly ThreadLocal<IWebDriver?> Driver = new();

    public static IWebDriver CurrentDriver => Driver.Value
                                           ?? throw new InvalidOperationException("WebDriver has not been initialized.");

    public static void SetDriver(IWebDriver webDriver)
    {
        Driver.Value = webDriver;
    }

    public static void QuitDriver()
    {
        if (Driver.Value is null)
        {
            return;
        }

        Driver.Value.Quit();
        Driver.Value.Dispose();
        Driver.Value = null;
    }
}
