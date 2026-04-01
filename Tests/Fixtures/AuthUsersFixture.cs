using AutomationFramework.Utilities.Configuration;

namespace AutomationFramework.Tests.Fixtures;

public sealed record AuthUser(string Username, string Password)
{
    public bool IsConfigured => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
}

public static class AuthUsersFixture
{
    public const string InvalidCredentialsErrorText = "Invalid username or password!";

    public static AuthUser GetValidUser(TestSettings settings)
    {
        return new AuthUser(settings.Username, settings.Password);
    }

    public static AuthUser GetInvalidUser()
    {
        return new AuthUser("invalid.user", "invalid.password");
    }
}