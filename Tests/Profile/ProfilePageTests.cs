using AutomationFramework.Pages;
using AutomationFramework.Utilities.Driver;
using NUnit.Framework;

namespace AutomationFramework.Tests.Profile;

/// <summary>
/// Covers guest profile page checks on DemoQA.
/// </summary>
[TestFixture]
public class ProfilePageTests : BaseTest
{
    /// <summary>
    /// Validates that profile navigation link is visible on profile page.
    /// </summary>
    [Test]
    public void profilePage_shouldDisplayProfileNavigationLink()
    {
        var profilePage = new ProfilePage(DriverManager.CurrentDriver);

        profilePage.open(Settings.BaseUrl);

        Assert.That(profilePage.isProfileNavigationLinkVisible(), Is.True);
    }

    /// <summary>
    /// Validates that login link is visible for guest users on profile page.
    /// </summary>
    [Test]
    public void profilePage_shouldDisplayLoginLinkForGuests()
    {
        var profilePage = new ProfilePage(DriverManager.CurrentDriver);

        profilePage.open(Settings.BaseUrl);

        Assert.That(profilePage.isLoginLinkVisible(), Is.True);
    }

    /// <summary>
    /// Validates that register link is visible for guest users on profile page.
    /// </summary>
    [Test]
    public void profilePage_shouldDisplayRegisterLinkForGuests()
    {
        var profilePage = new ProfilePage(DriverManager.CurrentDriver);

        profilePage.open(Settings.BaseUrl);

        Assert.That(profilePage.isRegisterLinkVisible(), Is.True);
    }
}
