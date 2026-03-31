using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA Book Store page.
/// </summary>
public class BookStorePage(IWebDriver driver) : BasePage(driver)
{
    /// <summary>
    /// Checks whether current route is the Book Store page.
    /// </summary>
    public bool IsOnBookStorePage()
    {
        return IsCurrentUrlContaining("/books");
    }

    /// <summary>
    /// Checks whether the Book Store heading is visible.
    /// </summary>
    public bool IsBookStoreHeadingVisible()
    {
        return IsVisible(GetBookStoreHeading());
    }

    /// <summary>
    /// Checks whether the search textbox is visible.
    /// </summary>
    public bool IsSearchTextboxVisible()
    {
        return IsVisible(GetSearchTextbox());
    }

    private static By GetBookStoreHeading()
    {
        return SelectorFactory.GetByRole("heading", "Book Store");
    }

    private static By GetSearchTextbox()
    {
        return SelectorFactory.GetByRole("textbox", "Type to search");
    }
}