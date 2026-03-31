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
    private void navigateFromProfileNotice(Action<ProfilePage> noticeNavigationAction)
    {
        var profilePage = openProfilePage();
        noticeNavigationAction(profilePage);
    }

    /// <summary>
    /// Validates that a guest can move from Profile notice to Login page.
    /// </summary>
    [Test]
    public void e2e_guestFromProfile_canNavigateToLoginPage()
    {
        var loginPage = new LoginPage(DriverManager.CurrentDriver);

        navigateFromProfileNotice(p => p.openLoginFromNotice());

        Assert.That(loginPage.isOnLoginPage(), Is.True);
        Assert.That(loginPage.isLoginFormVisible(), Is.True);
    }

    /// <summary>
    /// Validates that a guest can move from Profile notice to Register page.
    /// </summary>
    [Test]
    public void e2e_guestFromProfile_canNavigateToRegisterPage()
    {
        var registerPage = new RegisterPage(DriverManager.CurrentDriver);

        navigateFromProfileNotice(p => p.openLoginFromNotice());

        Assert.That(registerPage.isOnRegisterPage(), Is.True);
        Assert.That(registerPage.isElementVisible(RegisterPage.RegisterElement.RegisterHeading), Is.True);
    }

    /// <summary>
    /// Validates that a guest can move from Login page to Book Store page.
    /// </summary>
    [Test]
    public void e2e_guestFromLogin_canNavigateToBookStorePage()
    {
        var loginPage = openLoginPage();
        var bookStorePage = new BookStorePage(DriverManager.CurrentDriver);

        loginPage.openBookStore();

        Assert.That(bookStorePage.isOnBookStorePage(), Is.True);
        Assert.That(bookStorePage.isSearchTextboxVisible(), Is.True);
    }
}