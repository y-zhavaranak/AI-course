using AutomationFramework.Pages;
using AutomationFramework.Utilities.Driver;
using NUnit.Framework;

namespace AutomationFramework.Tests.Example;

[TestFixture]
public class HomePageTests : BaseTest
{
    [Test]
    public void HomePage_Title_Should_Not_Be_Empty()
    {
        var page = new HomePage(DriverManager.CurrentDriver);

        page.open(Settings.BaseUrl);
        var title = page.getPageTitle();

        Assert.That(title, Is.Not.Empty);
    }
}
