using OpenQA.Selenium;

namespace AutomationFramework.Pages.Checkout;

/// <summary>
/// Represents product listing interactions for checkout flows.
/// </summary>
public class InventoryPage(IWebDriver driver) : BasePage(driver)
{
    public bool IsLoaded()
    {
        return IsCurrentUrlContaining("inventory") && IsVisible(GetInventoryContainer());
    }

    public bool IsProductListed(string productName)
    {
        var productLocator = By.XPath($"//div[@data-test='inventory-item-name' and normalize-space()={ToXPathLiteral(productName)}]");
        return IsVisible(productLocator);
    }

    public void AddProductToCart(string productName)
    {
        var addToCartButton = By.XPath($"//div[@data-test='inventory-item' and .//div[@data-test='inventory-item-name' and normalize-space()={ToXPathLiteral(productName)}]]//button[contains(@id,'add-to-cart')]");
        Click(addToCartButton);
    }

    public string GetCartBadgeCount()
    {
        return GetText(GetCartBadge());
    }

    public void OpenCart()
    {
        Click(GetCartLink());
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

    private static By GetInventoryContainer() => By.Id("inventory_container");

    private static By GetCartBadge() => By.CssSelector("[data-test='shopping-cart-badge']");

    private static By GetCartLink() => By.CssSelector("[data-test='shopping-cart-link']");
}