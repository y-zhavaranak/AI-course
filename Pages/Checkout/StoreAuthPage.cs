using OpenQA.Selenium;

namespace AutomationFramework.Pages.Checkout;

/// <summary>
/// Represents authentication page behaviors for checkout-capable storefronts.
/// </summary>
public class StoreAuthPage(IWebDriver driver) : BasePage(driver)
{
    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl.TrimEnd('/'));
    }

    public void LoginAs(string username, string password)
    {
        Type(GetUsernameInput(), username);
        Type(GetPasswordInput(), password);
        Click(GetLoginButton());
    }

    public bool IsAuthErrorVisible()
    {
        return IsVisible(GetAuthError());
    }

    public string GetAuthErrorText()
    {
        return GetText(GetAuthError());
    }

    private static By GetUsernameInput() => By.CssSelector("[data-test='username']");

    private static By GetPasswordInput() => By.CssSelector("[data-test='password']");

    private static By GetLoginButton() => By.CssSelector("[data-test='login-button']");

    private static By GetAuthError() => By.CssSelector("[data-test='error']");
}