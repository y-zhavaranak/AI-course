using Newtonsoft.Json.Linq;

namespace AutomationFramework.Utilities.Configuration;

public static class ConfigurationManager
{
    private static readonly Lazy<TestSettings> _settingsLazy = new(LoadSettings);

    public static TestSettings Settings => _settingsLazy.Value;

    private static TestSettings LoadSettings()
    {
        var baseDirectoryPath = AppContext.BaseDirectory;
        var appSettingsPath = Path.Combine(baseDirectoryPath, "appsettings.json");

        if (!File.Exists(appSettingsPath))
        {
            appSettingsPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        }

        if (!File.Exists(appSettingsPath))
        {
            return new TestSettings();
        }

        var json = File.ReadAllText(appSettingsPath);
        var root = JObject.Parse(json);
        var section = root["TestSettings"];

        if (section is null)
        {
            return new TestSettings();
        }

        return section.ToObject<TestSettings>() ?? new TestSettings();
    }
}