# Selenium + NUnit C# Automation Framework

Base framework structure for UI automation using Selenium WebDriver and NUnit.

Target demo site: https://demoqa.com

## Structure

- `Pages/` - page objects
- `Components/` - reusable UI components
- `Tests/` - test classes and test fixtures
- `Utilities/` - drivers, config, waits, and helpers

## Run tests

```bash
dotnet restore
dotnet test

# Run only ProfilePage tests
dotnet test --filter "FullyQualifiedName~ProfilePageTests"

# Run E2E guest flow tests
dotnet test --filter "FullyQualifiedName~GuestUserFlowsTests"
```

## Configuration

Edit `appsettings.json` for base URL, browser, and wait settings.
