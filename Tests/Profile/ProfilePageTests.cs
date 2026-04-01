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
    private void AssertProfileCondition(Func<ProfilePage, bool> condition)
    {
        var profilePage = OpenProfilePage();
        Assert.That(condition(profilePage), Is.True);
    }

    /// <summary>
    /// Validates that profile navigation link is visible on profile page.
    /// </summary>
    [Test]
    public void ProfilePage_ShouldDisplayProfileNavigationLink()
    {
        AssertProfileCondition(profilePage => profilePage.IsProfileNavigationLinkVisible());
    }

    /// <summary>
    /// Validates that login link is visible for guest users on profile page.
    /// </summary>
    [Test]
    public void ProfilePage_ShouldDisplayLoginLinkForGuests()
    {
        AssertProfileCondition(profilePage => profilePage.IsLoginLinkVisible());
    }

    /// <summary>
    /// Validates that register link is visible for guest users on profile page.
    /// </summary>
    [Test]
    public void ProfilePage_ShouldDisplayRegisterLinkForGuests()
    {
        AssertProfileCondition(profilePage => profilePage.IsRegisterLinkVisible());
    }
}