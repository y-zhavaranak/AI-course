using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationFramework.Pages.Checkout;

/// <summary>
/// Represents product results page with collection-oriented helpers.
/// </summary>
public class ResultsPage(IWebDriver driver) : BasePage(driver)
{
    public bool IsLoaded()
    {
        return IsCurrentUrlContaining("inventory") && IsVisible(GetResultsContainer());
    }

    public void ApplyPriceLowToHighFilter()
    {
        var sortDropdown = new SelectElement(Wait.WaitForVisible(GetSortDropdown()));
        sortDropdown.SelectByValue("lohi");
    }

    public IReadOnlyList<decimal> GetAllPrices()
    {
        var priceElements = Driver.FindElements(GetPriceLabels());

        return priceElements
            .Select(element => ParseCurrency(element.Text))
            .ToList();
    }

    public IReadOnlyList<string> GetAllProductNames()
    {
        var nameElements = Driver.FindElements(GetProductNameLabels());

        return nameElements
            .Select(element => element.Text.Trim())
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .ToList();
    }

    private static decimal ParseCurrency(string text)
    {
        return decimal.Parse(text.Replace("$", string.Empty).Trim(), CultureInfo.InvariantCulture);
    }

    private static By GetResultsContainer() => By.Id("inventory_container");

    private static By GetSortDropdown() => By.CssSelector("[data-testid='product-sort-container']");
    
    private static By GetPriceLabels() => By.CssSelector("[data-test='inventory-item-price']");

    private static By GetProductNameLabels() => By.CssSelector("[data-test='inventory-item-name']");
}