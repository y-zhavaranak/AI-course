using AutomationFramework.Pages;
using AutomationFramework.Tests.Fixtures;
using AutomationFramework.Utilities.Driver;
using NUnit.Framework;

namespace AutomationFramework.Tests.Specs;

[TestFixture]
public class AuthAndHomeSpec : BaseTest
{
    [Test]
    public void Positive_HomePage_ShouldDisplayNonEmptyTitle()
    {
        // Arrange
        var homePage = new HomePage(DriverManager.CurrentDriver);

        // Act
        homePage.Open(Settings.BaseUrl);
        var title = homePage.GetPageTitle();

        // Assert
        Assert.That(title, Is.Not.Empty);
    }

    [Test]
    public void Positive_AuthPage_WithValidUser_ShouldNavigateToProfile()
    {
        // Arrange
        var validUser = AuthUsersFixture.GetValidUser(Settings);

        if (!validUser.IsConfigured)
        {
            Assert.Ignore("Valid auth user is not configured in appsettings TestSettings.Username/Password.");
        }

        var authPage = OpenAuthPage();

        // Act
        authPage.LoginAs(validUser.Username, validUser.Password);

        // Assert
        Assert.That(authPage.IsOnProfilePage(), Is.True);
    }

    [Test]
    public void Negative_AuthPage_WithInvalidUser_ShouldShowErrorText()
    {
        // Arrange
        var invalidUser = AuthUsersFixture.GetInvalidUser();
        var authPage = OpenAuthPage();

        // Act
        authPage.LoginAs(invalidUser.Username, invalidUser.Password);

        // Assert
        Assert.That(authPage.IsLoginFormVisible(), Is.True);
        Assert.That(authPage.IsAuthErrorVisible(), Is.True);
        Assert.That(authPage.GetAuthErrorText(), Does.Contain(AuthUsersFixture.InvalidCredentialsErrorText));
    }
}