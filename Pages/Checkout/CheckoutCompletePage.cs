using OpenQA.Selenium;

namespace AutomationFramework.Pages.Checkout;

/// <summary>
/// Represents checkout completion step.
/// </summary>
public class CheckoutCompletePage(IWebDriver driver) : BasePage(driver)
{
    public bool IsCompletionHeaderVisible()
    {
        return IsVisible(GetCompletionHeader());
    }

    public string GetCompletionHeaderText()
    {
        return GetText(GetCompletionHeader());
    }

    private static By GetCompletionHeader() => By.CssSelector("[data-test='complete-header']");
}