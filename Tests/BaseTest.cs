using AutomationFramework.Utilities.Configuration;
using AutomationFramework.Utilities.Driver;
using AutomationFramework.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace AutomationFramework.Tests;

/// <summary>
/// Provides shared test setup and teardown for UI tests.
/// </summary>
public abstract class BaseTest
{
    protected TestSettings Settings = null!;

    [SetUp]
    /// <summary>
    /// Creates a fresh browser session before each test.
    /// </summary>
    public void SetUp()
    {
        Settings = ConfigurationManager.Settings;
        var driver = DriverFactory.CreateWebDriver(Settings);
        DriverManager.SetDriver(driver);
    }

    [TearDown]
    /// <summary>
    /// Cleans up browser resources after each test.
    /// </summary>
    public void TearDown()
    {
        DriverManager.QuitDriver();
    }

    /// <summary>
    /// Creates and opens the profile page using the configured base URL.
    /// </summary>
    protected ProfilePage OpenProfilePage()
    {
        return OpenPage(driver => new ProfilePage(driver), page => page.Open(Settings.BaseUrl));
    }

    /// <summary>
    /// Creates and opens the authentication page using the configured base URL.
    /// </summary>
    protected AuthPage OpenAuthPage()
    {
        return OpenPage(driver => new AuthPage(driver), page => page.Open(Settings.BaseUrl));
    }

    /// <summary>
    /// Creates and opens the login page using the configured base URL.
    /// </summary>
    protected AuthPage OpenLoginPage()
    {
        return OpenAuthPage();
    }

    private TPage OpenPage<TPage>(Func<IWebDriver, TPage> pageFactory, Action<TPage> openAction)
    {
        var page = pageFactory(DriverManager.CurrentDriver);
        openAction(page);
        return page;
    }
}