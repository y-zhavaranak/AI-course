namespace AutomationFramework.Utilities.Configuration;

/// <summary>
/// Defines test runtime settings loaded from configuration.
/// </summary>
public class TestSettings
{
    /// <summary>
    /// Gets or sets the base URL for the application under test.
    /// </summary>
    public string BaseUrl { get; set; } = "https://demoqa.com";

    /// <summary>
    /// Gets or sets the username used for authentication.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the password used for authentication.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the browser type.
    /// </summary>
    public string Browser { get; set; } = "chrome";

    /// <summary>
    /// Gets or sets a value indicating whether the browser runs in headless mode.
    /// </summary>
    public bool Headless { get; set; }

    /// <summary>
    /// Gets or sets the implicit wait timeout in seconds.
    /// </summary>
    public int ImplicitWaitSeconds { get; set; } = 5;

    /// <summary>
    /// Gets or sets the explicit wait timeout in seconds.
    /// </summary>
    public int ExplicitWaitSeconds { get; set; } = 10;
}
