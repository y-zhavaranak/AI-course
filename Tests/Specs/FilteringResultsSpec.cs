using AutomationFramework.Pages.Checkout;
using AutomationFramework.Tests.Fixtures;
using AutomationFramework.Utilities.Driver;
using NUnit.Framework;

namespace AutomationFramework.Tests.Specs;

[TestFixture]
public class FilteringResultsSpec : BaseTest
{
    [Test]
    public void ResultsFilter_AfterPriceFilter_AllDisplayedItemsShouldBeAtOrBelowThreshold()
    {
        if (!IsSauceDemoStore())
        {
            Assert.Ignore("Filtering results spec requires a SauceDemo base URL (https://www.saucedemo.com).");
        }

        const decimal maxAllowedPrice = 50m;

        var user = CheckoutFlowFixture.GetValidUser(Settings);
        var authPage = new StoreAuthPage(DriverManager.CurrentDriver);
        var resultsPage = new ResultsPage(DriverManager.CurrentDriver);

        // Arrange
        authPage.Open(Settings.BaseUrl);
        authPage.LoginAs(user.Username, user.Password);
        Assert.That(resultsPage.IsLoaded(), Is.True);

        // Act
        resultsPage.ApplyPriceLowToHighFilter();
        var prices = resultsPage.GetAllPrices();

        // Assert (for all items, not just one)
        Assert.That(prices, Is.Not.Empty);
        Assert.That(prices, Has.All.LessThanOrEqualTo(maxAllowedPrice));
    }

    private bool IsSauceDemoStore()
    {
        return Settings.BaseUrl.Contains("saucedemo.com", StringComparison.OrdinalIgnoreCase);
    }
}