using OpenQA.Selenium;

namespace AutomationFramework.Pages.Checkout;

/// <summary>
/// Represents checkout customer information step.
/// </summary>
public class CheckoutInformationPage(IWebDriver driver) : BasePage(driver)
{
    public void FillCustomerInformation(string firstName, string lastName, string postalCode)
    {
        Type(GetFirstNameInput(), firstName);
        Type(GetLastNameInput(), lastName);
        Type(GetPostalCodeInput(), postalCode);
    }

    public void Continue()
    {
        Click(GetContinueButton());
    }

    private static By GetFirstNameInput() => By.CssSelector("[data-test='firstName']");

    private static By GetLastNameInput() => By.CssSelector("[data-test='lastName']");

    private static By GetPostalCodeInput() => By.CssSelector("[data-test='postalCode']");

    private static By GetContinueButton() => By.CssSelector("[data-test='continue']");
}