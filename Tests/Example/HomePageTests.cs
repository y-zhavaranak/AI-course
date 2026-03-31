using AutomationFramework.Pages;
using AutomationFramework.Utilities.Driver;
using NUnit.Framework;

namespace AutomationFramework.Tests.Example;

[TestFixture]
public class HomePageTests : BaseTest
{
    [Test]
    public void HomePage_Title_ShouldNotBeEmpty()
    {
        var page = new HomePage(DriverManager.CurrentDriver);

        page.Open(Settings.BaseUrl);
        var title = page.GetPageTitle();

        Assert.That(title, Is.Not.Empty);
    }
}