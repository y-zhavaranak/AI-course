using AutomationFramework.Utilities.Configuration;
using AutomationFramework.Utilities.Driver;
using AutomationFramework.Pages;
using NUnit.Framework;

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
    public void setUp()
    {
        Settings = ConfigurationManager.Settings;
        var driver = DriverFactory.CreateWebDriver(Settings);
        DriverManager.SetDriver(driver);
    }

    [TearDown]
    /// <summary>
    /// Cleans up browser resources after each test.
    /// </summary>
    public void tearDown()
    {
        DriverManager.QuitDriver();
    }
    
    /// <summary>
    /// Creates and opens the profile page using the configured base URL.
    /// </summary>
    protected ProfilePage openProfilePage()
    {
        var profilePage = new ProfilePage(DriverManager.CurrentDriver);
        profilePage.open(Settings.BaseUrl);
        return profilePage;
    }

    /// <summary>
    /// Creates and opens the login page using the configured base URL.
    /// </summary>
    protected LoginPage openLoginPage()
    {
        var loginPage = new LoginPage(DriverManager.CurrentDriver);
        loginPage.open(Settings.BaseUrl);
        return loginPage;
    }
}
