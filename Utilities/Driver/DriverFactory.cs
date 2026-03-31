using AutomationFramework.Utilities.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace AutomationFramework.Utilities.Driver;

public static class DriverFactory
{
    public static IWebDriver CreateWebDriver(TestSettings settings)
    {
        IWebDriver driver = settings.Browser.Trim().ToLowerInvariant() switch
        {
            "firefox" => BuildFirefoxDriver(settings.Headless),
            _ => BuildChromeDriver(settings.Headless)
        };

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(settings.ImplicitWaitSeconds);
        driver.Manage().Window.Maximize();

        return driver;
    }

    private static IWebDriver BuildChromeDriver(bool headless)
    {
        var options = new ChromeOptions();

        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");

        return new ChromeDriver(options);
    }

    private static IWebDriver BuildFirefoxDriver(bool headless)
    {
        var options = new FirefoxOptions();

        if (headless)
        {
            options.AddArgument("-headless");
        }

        return new FirefoxDriver(options);
    }
}
