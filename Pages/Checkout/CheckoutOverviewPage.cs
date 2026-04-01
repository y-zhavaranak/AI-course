using System.Globalization;
using OpenQA.Selenium;

namespace AutomationFramework.Pages.Checkout;

/// <summary>
/// Represents checkout overview step with order totals.
/// </summary>
public class CheckoutOverviewPage(IWebDriver driver) : BasePage(driver)
{
    public decimal GetItemTotal()
    {
        return ParseCurrencyAmount(GetText(GetItemTotalLabel()));
    }

    public decimal GetTaxTotal()
    {
        return ParseCurrencyAmount(GetText(GetTaxTotalLabel()));
    }

    public decimal GetGrandTotal()
    {
        return ParseCurrencyAmount(GetText(GetGrandTotalLabel()));
    }

    public void FinishCheckout()
    {
        Click(GetFinishButton());
    }

    private static decimal ParseCurrencyAmount(string labelText)
    {
        var amountPart = labelText.Split('$').LastOrDefault();

        if (string.IsNullOrWhiteSpace(amountPart))
        {
            return 0m;
        }

        return decimal.Parse(amountPart.Trim(), CultureInfo.InvariantCulture);
    }

    private static By GetItemTotalLabel() => By.CssSelector("[data-test='subtotal-label']");

    private static By GetTaxTotalLabel() => By.CssSelector("[data-test='tax-label']");

    private static By GetGrandTotalLabel() => By.CssSelector("[data-test='total-label']");

    private static By GetFinishButton() => By.CssSelector("[data-test='finish']");
}