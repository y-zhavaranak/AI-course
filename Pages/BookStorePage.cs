using AutomationFramework.Utilities.Selectors;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationFramework.Pages;

/// <summary>
/// Represents the DemoQA Book Store page.
/// </summary>
public class BookStorePage(IWebDriver driver) : BasePage(driver)
{
    private static readonly By[] RowsPerPageDropdownLocators =
    [
        By.Id("pageSizeSelect"),
        By.CssSelector("select[aria-label*='rows']"),
        By.CssSelector("div.select-wrap.-pageSizeOptions select"),
        By.TagName("select")
    ];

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

    /// <summary>
    /// Tries to select rows-per-page value using the Book Store dropdown.
    /// </summary>
    public bool TrySelectRowsPerPage(int rowsPerPage)
    {
        if (!TryGetRowsPerPageSelectElement(out var selectElement))
        {
            return false;
        }

        selectElement.SelectByValue(rowsPerPage.ToString());

        return true;
    }

    /// <summary>
    /// Gets currently selected rows-per-page dropdown value.
    /// </summary>
    public string GetSelectedRowsPerPageValue()
    {
        if (!TryGetRowsPerPageSelectElement(out var selectElement))
        {
            return string.Empty;
        }

        return selectElement.SelectedOption.GetAttribute("value") ?? string.Empty;
    }

    private bool TryGetRowsPerPageSelectElement(out SelectElement selectElement)
    {
        if (!TryGetRowsPerPageDropdownElement(out var dropdown))
        {
            selectElement = null!;
            return false;
        }

        selectElement = new SelectElement(dropdown);
        return true;
    }

    private bool TryGetRowsPerPageDropdownElement(out IWebElement dropdownElement)
    {
        foreach (var locator in RowsPerPageDropdownLocators)
        {
            var candidates = Driver.FindElements(locator);
            var visibleElement = candidates.FirstOrDefault(element => element.Displayed);

            if (visibleElement is not null)
            {
                dropdownElement = visibleElement;
                return true;
            }
        }

        dropdownElement = null!;
        return false;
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