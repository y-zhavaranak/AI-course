using AutomationFramework.Pages.Checkout;
using AutomationFramework.Tests.Fixtures;
using AutomationFramework.Utilities.Driver;
using NUnit.Framework;

namespace AutomationFramework.Tests.Specs;

[TestFixture]
public class CheckoutFlowsSpec : BaseTest
{
    [Test]
    public void CheckoutRevenuePath_SearchAddCartVerifyTotalsAndCompleteOrder()
    {
        if (!IsSauceDemoStore())
        {
            Assert.Ignore("Checkout flow spec requires a SauceDemo base URL (https://www.saucedemo.com).");
        }

        var user = CheckoutFlowFixture.GetValidUser(Settings);
        var customer = CheckoutFlowFixture.GetCheckoutCustomer();
        var product = CheckoutFlowFixture.GetRevenueCriticalProduct();

        var authPage = new StoreAuthPage(DriverManager.CurrentDriver);
        var inventoryPage = new InventoryPage(DriverManager.CurrentDriver);
        var cartPage = new CartPage(DriverManager.CurrentDriver);
        var checkoutInformationPage = new CheckoutInformationPage(DriverManager.CurrentDriver);
        var checkoutOverviewPage = new CheckoutOverviewPage(DriverManager.CurrentDriver);
        var checkoutCompletePage = new CheckoutCompletePage(DriverManager.CurrentDriver);

        // Step 1: Authenticate
        authPage.Open(Settings.BaseUrl);
        authPage.LoginAs(user.Username, user.Password);
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        // Step 2: Search product and add to cart
        Assert.That(inventoryPage.IsProductListed(product.Name), Is.True);
        inventoryPage.AddProductToCart(product.Name);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo("1"));

        // Step 3: Open cart and start checkout
        inventoryPage.OpenCart();
        Assert.That(cartPage.IsProductInCart(product.Name), Is.True);
        cartPage.StartCheckout();

        // Step 4: Provide customer info
        checkoutInformationPage.FillCustomerInformation(customer.FirstName, customer.LastName, customer.PostalCode);
        checkoutInformationPage.Continue();

        // Step 5: Verify totals and complete checkout
        var itemTotal = checkoutOverviewPage.GetItemTotal();
        var taxTotal = checkoutOverviewPage.GetTaxTotal();
        var grandTotal = checkoutOverviewPage.GetGrandTotal();

        Assert.That(itemTotal, Is.GreaterThan(0m));
        Assert.That(taxTotal, Is.GreaterThan(0m));
        Assert.That(grandTotal, Is.EqualTo(itemTotal + taxTotal));

        checkoutOverviewPage.FinishCheckout();

        // Step 6: Confirm order success
        Assert.That(checkoutCompletePage.IsCompletionHeaderVisible(), Is.True);
        Assert.That(checkoutCompletePage.GetCompletionHeaderText(), Does.Contain("Thank you for your order"));
    }

    [Test]
    public void CheckoutRevenuePath_InvalidUser_ShouldShowVisibleAuthError()
    {
        if (!IsSauceDemoStore())
        {
            Assert.Ignore("Checkout flow spec requires a SauceDemo base URL (https://www.saucedemo.com).");
        }

        var invalidUser = CheckoutFlowFixture.GetInvalidUser();
        var authPage = new StoreAuthPage(DriverManager.CurrentDriver);

        // Step 1: Attempt login with invalid credentials
        authPage.Open(Settings.BaseUrl);
        authPage.LoginAs(invalidUser.Username, invalidUser.Password);

        // Step 2: Verify visible error text
        Assert.That(authPage.IsAuthErrorVisible(), Is.True);
        Assert.That(authPage.GetAuthErrorText(), Does.Contain(CheckoutFlowFixture.InvalidCredentialsErrorText));
    }

    private bool IsSauceDemoStore()
    {
        return Settings.BaseUrl.Contains("saucedemo.com", StringComparison.OrdinalIgnoreCase);
    }
}