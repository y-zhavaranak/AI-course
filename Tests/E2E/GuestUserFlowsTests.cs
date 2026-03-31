using AutomationFramework.Pages;
using AutomationFramework.Utilities.Driver;
using NUnit.Framework;

namespace AutomationFramework.Tests.E2E;

/// <summary>
/// Validates guest user end-to-end journeys across DemoQA Book Store pages.
/// </summary>
[TestFixture]
public class GuestUserFlowsTests : BaseTest
{
    /// <summary>
    /// Validates that a guest can move from Profile notice to Login page.
    /// </summary>
    [Test]
    public void e2e_guestFromProfile_canNavigateToLoginPage()
    {
        var profilePage = new ProfilePage(DriverManager.CurrentDriver);
        var loginPage = new LoginPage(DriverManager.CurrentDriver);

        profilePage.open(Settings.BaseUrl);
        profilePage.openLoginFromNotice();

        Assert.That(loginPage.isOnLoginPage(), Is.True);
        Assert.That(loginPage.isLoginFormVisible(), Is.True);
    }

    /// <summary>
    /// Validates that a guest can move from Profile notice to Register page.
    /// </summary>
    [Test]
    public void e2e_guestFromProfile_canNavigateToRegisterPage()
    {
        var profilePage = new ProfilePage(DriverManager.CurrentDriver);
        var registerPage = new RegisterPage(DriverManager.CurrentDriver);

        profilePage.open(Settings.BaseUrl);
        profilePage.openRegisterFromNotice();

        Assert.That(registerPage.isOnRegisterPage(), Is.True);
        Assert.That(registerPage.isElementVisible(RegisterPage.RegisterElement.RegisterHeading), Is.True);
    }

    /// <summary>
    /// Validates that a guest can move from Login page to Book Store page.
    /// </summary>
    [Test]
    public void e2e_guestFromLogin_canNavigateToBookStorePage()
    {
        var loginPage = new LoginPage(DriverManager.CurrentDriver);
        var bookStorePage = new BookStorePage(DriverManager.CurrentDriver);

        loginPage.open(Settings.BaseUrl);
        loginPage.openBookStore();

        Assert.That(bookStorePage.isOnBookStorePage(), Is.True);
        Assert.That(bookStorePage.isSearchTextboxVisible(), Is.True);
    }
}