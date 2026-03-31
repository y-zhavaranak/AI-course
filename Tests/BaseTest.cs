using AutomationFramework.Utilities.Configuration;
using AutomationFramework.Utilities.Driver;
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
}
