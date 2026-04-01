using AutomationFramework.Utilities.Configuration;

namespace AutomationFramework.Tests.Fixtures;

public sealed record CheckoutUser(string Username, string Password);

public sealed record CheckoutCustomer(string FirstName, string LastName, string PostalCode);

public sealed record CheckoutProduct(string Name);

public static class CheckoutFlowFixture
{
    public const string InvalidCredentialsErrorText = "Username and password do not match";

    public static CheckoutUser GetValidUser(TestSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.Username) && !string.IsNullOrWhiteSpace(settings.Password))
        {
            return new CheckoutUser(settings.Username, settings.Password);
        }

        return new CheckoutUser("standard_user", "secret_sauce");
    }

    public static CheckoutUser GetInvalidUser()
    {
        return new CheckoutUser("invalid_user", "invalid_password");
    }

    public static CheckoutCustomer GetCheckoutCustomer()
    {
        return new CheckoutCustomer("John", "Buyer", "10001");
    }

    public static CheckoutProduct GetRevenueCriticalProduct()
    {
        return new CheckoutProduct("Sauce Labs Backpack");
    }
}