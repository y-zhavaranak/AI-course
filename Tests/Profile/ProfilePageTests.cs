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
    public void ProfilePage_ShouldDisplayProfileNavigationLink()
    {
        var profilePage = OpenProfilePage();

        Assert.That(profilePage.IsProfileNavigationLinkVisible(), Is.True);
    }

    /// <summary>
    /// Validates that login link is visible for guest users on profile page.
    /// </summary>
    [Test]
    public void ProfilePage_ShouldDisplayLoginLinkForGuests()
    {
        var profilePage = OpenProfilePage();

        Assert.That(profilePage.IsLoginLinkVisible(), Is.True);
    }

    /// <summary>
    /// Validates that register link is visible for guest users on profile page.
    /// </summary>
    [Test]
    public void ProfilePage_ShouldDisplayRegisterLinkForGuests()
    {
        var profilePage = OpenProfilePage();

        Assert.That(profilePage.IsRegisterLinkVisible(), Is.True);
    }
}