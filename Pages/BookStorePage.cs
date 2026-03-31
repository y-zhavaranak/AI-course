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
    public bool isOnBookStorePage()
    {
        return isCurrentUrlContaining("/books");
    }

    /// <summary>
    /// Checks whether the Book Store heading is visible.
    /// </summary>
    public bool isBookStoreHeadingVisible()
    {
        return isVisible(getBookStoreHeading());
    }

    /// <summary>
    /// Checks whether the search textbox is visible.
    /// </summary>
    public bool isSearchTextboxVisible()
    {
        return isVisible(getSearchTextbox());
    }

    private static By getBookStoreHeading()
    {
        return SelectorFactory.getByRole("heading", "Book Store");
    }

    private static By getSearchTextbox()
    {
        return SelectorFactory.getByRole("textbox", "Type to search");
    }
}
