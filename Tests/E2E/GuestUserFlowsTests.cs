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
    private void NavigateFromProfileNotice(Action<ProfilePage> noticeNavigationAction)
    {
        var profilePage = OpenProfilePage();
        noticeNavigationAction(profilePage);
    }

    /// <summary>
    /// Validates that a guest can move from Profile notice to Login page.
    /// </summary>
    [Test]
    public void E2E_GuestFromProfile_CanNavigateToLoginPage()
    {
        var loginPage = new LoginPage(DriverManager.CurrentDriver);

        NavigateFromProfileNotice(p => p.OpenLoginFromNotice());

        Assert.That(loginPage.IsOnLoginPage(), Is.True);
        Assert.That(loginPage.IsLoginFormVisible(), Is.True);
    }

    /// <summary>
    /// Validates that a guest can move from Profile notice to Register page.
    /// </summary>
    [Test]
    public void E2E_GuestFromProfile_CanNavigateToRegisterPage()
    {
        var registerPage = new RegisterPage(DriverManager.CurrentDriver);

        NavigateFromProfileNotice(p => p.OpenRegisterFromNotice());

        Assert.That(registerPage.IsOnRegisterPage(), Is.True);
        Assert.That(registerPage.IsElementVisible(RegisterPage.RegisterElement.RegisterHeading), Is.True);
    }

    /// <summary>
    /// Validates that a guest can move from Login page to Book Store page.
    /// </summary>
    [Test]
    public void E2E_GuestFromLogin_CanNavigateToBookStorePage()
    {
        const int rowsPerPage = 10;

        var loginPage = OpenLoginPage();
        var bookStorePage = new BookStorePage(DriverManager.CurrentDriver);

        loginPage.OpenBookStore();
        var rowsPerPageWasSelected = bookStorePage.TrySelectRowsPerPage(rowsPerPage);

        Assert.That(bookStorePage.IsOnBookStorePage(), Is.True);
        Assert.That(bookStorePage.IsSearchTextboxVisible(), Is.True);

        if (rowsPerPageWasSelected)
        {
            Assert.That(bookStorePage.GetSelectedRowsPerPageValue(), Is.EqualTo(rowsPerPage.ToString()));
        }
    }
}