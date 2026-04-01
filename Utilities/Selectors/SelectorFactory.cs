using OpenQA.Selenium;

namespace AutomationFramework.Utilities.Selectors;

/// <summary>
/// Provides reusable selector builders following role/label/test-id conventions.
/// </summary>
public static class SelectorFactory
{
    /// <summary>
    /// Builds a selector by semantic role and accessible name.
    /// </summary>
    public static By GetByRole(string role, string name)
    {
        var normalizedRole = role.Trim().ToLowerInvariant();
        var lowerValue = ToXPathLiteral(name.Trim().ToLowerInvariant());

        return normalizedRole switch
        {
            "button" => By.XPath($"//button[translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue} or translate(@aria-label,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue}] | //input[(@type='submit' or @type='button') and (translate(@value,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue} or translate(@aria-label,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue})]"),
            "link" => By.XPath($"//a[translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue} or translate(@aria-label,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue}]"),
            "heading" => By.XPath($"//h1[contains(translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),{lowerValue})] | //h2[contains(translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),{lowerValue})] | //h3[contains(translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),{lowerValue})] | //h4[contains(translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),{lowerValue})] | //h5[contains(translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),{lowerValue})] | //h6[contains(translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),{lowerValue})] | //div[contains(@class,'main-header') and contains(translate(normalize-space(),'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'),{lowerValue})]"),
            "textbox" => By.XPath($"//input[(@type='text' or @type='password' or not(@type)) and (translate(@placeholder,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue} or translate(@aria-label,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue} or translate(@name,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue})] | //textarea[translate(@placeholder,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue} or translate(@aria-label,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue} or translate(@name,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')={lowerValue}]"),
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unsupported role. Supported values: button, link, heading, textbox.")
        };
    }

    /// <summary>
    /// Builds a selector by associated form-field label text.
    /// </summary>
    public static By GetByLabel(string label)
    {
        var value = ToXPathLiteral(label.Trim());
        return By.XPath($"//*[@id = //label[normalize-space()={value}]/@for] | //label[normalize-space()={value}]/following::input[1] | //label[normalize-space()={value}]/following::textarea[1] | //label[normalize-space()={value}]/following::select[1]");
    }

    /// <summary>
    /// Builds a selector by data-testid value.
    /// </summary>
    public static By GetByTestId(string testId)
    {
        return By.CssSelector($"[data-testid='{testId}']");
    }

    /// <summary>
    /// Converts text to a safe XPath literal.
    /// </summary>
    public static string ToXPathLiteral(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return "''";
        }

        if (!value.Contains('\''))
        {
            return $"'{value}'";
        }

        var parts = value.Split('\'');
        var fragments = parts.Select(part => $"'{part}'").ToList();
        return $"concat({string.Join(", \"'\", ", fragments)})";
    }
}