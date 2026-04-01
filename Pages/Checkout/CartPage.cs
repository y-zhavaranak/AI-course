using OpenQA.Selenium;

namespace AutomationFramework.Pages.Checkout;

/// <summary>
/// Represents cart page interactions.
/// </summary>
public class CartPage(IWebDriver driver) : BasePage(driver)
{
    public bool IsProductInCart(string productName)
    {
        var productNameLocator = By.XPath($"//div[@data-test='inventory-item-name' and normalize-space()={ToXPathLiteral(productName)}]");
        return IsVisible(productNameLocator);
    }

    public void StartCheckout()
    {
        Click(GetCheckoutButton());
    }

    private static string ToXPathLiteral(string value)
    {
        if (!value.Contains('\''))
        {
            return $"'{value}'";
        }

        var parts = value.Split('\'');
        var fragments = parts.Select(part => $"'{part}'").ToList();
        return $"concat({string.Join(", \"'\", ", fragments)})";
    }

    private static By GetCheckoutButton() => By.CssSelector("[data-test='checkout']");
}