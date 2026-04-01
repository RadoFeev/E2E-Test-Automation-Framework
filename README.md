# Selenium Automation Framework in C#

This repository contains a ready-to-run Selenium UI automation framework in C# using .NET, NUnit, the Page Object Model, ExtentReports, retry support, parallel execution, and GitHub Actions CI.

## Target Application

The sample tests use [SauceDemo](https://www.saucedemo.com/), a public demo e-commerce site that is commonly used for Selenium practice and framework demonstrations.

## Project Structure

```text
E2E-Test-Automation-Framework/
|-- .github/
|   `-- workflows/
|       `-- dotnet-tests.yml
|-- Config/
|   |-- ConfigurationManager.cs
|   |-- CredentialsSettings.cs
|   |-- ProductSettings.cs
|   `-- TestSettings.cs
|-- Drivers/
|   `-- WebDriverFactory.cs
|-- Pages/
|   |-- BasePage.cs
|   |-- CartPage.cs
|   |-- InventoryPage.cs
|   `-- LoginPage.cs
|-- Reports/
|   `-- .gitkeep
|-- Tests/
|   |-- BaseTest.cs
|   |-- ECommerceTests.cs
|   |-- LoginTests.cs
|   `-- TestAssemblySetup.cs
|-- Utils/
|   |-- ElementActions.cs
|   |-- FileHelper.cs
|   |-- Logger.cs
|   |-- ReportManager.cs
|   |-- RetryOnFailureAttribute.cs
|   |-- ScreenshotHelper.cs
|   `-- WaitHelper.cs
|-- .runsettings
|-- appsettings.json
|-- README.md
`-- SeleniumAutomationFramework.csproj
```

## Framework Highlights

- Page Object Model for separation of UI locators and test logic
- Centralized `BaseTest` with setup and teardown
- `WebDriverFactory` for Chrome execution in headed or headless mode
- `appsettings.json` driven execution settings
- Reusable wait and action helpers
- Failure screenshots and Extent HTML reporting
- Basic file logging
- Retry attribute for flaky test recovery
- NUnit parallel execution configuration
- GitHub Actions workflow for build, test, and result publishing

## Prerequisites

- .NET SDK 9.0 or later
- Google Chrome installed locally
- Internet access to reach SauceDemo

Selenium 4 uses Selenium Manager, so a separate ChromeDriver binary does not need to be committed to the repository.

## Configuration

Update [`appsettings.json`](/c:/Users/radostin.ignatov/Desktop/E2E-Test-Automation-Framework/appsettings.json) to control the environment:

- `BaseUrl`: target application URL
- `Browser`: currently supports `Chrome`
- `Headless`: `true` for headless execution, `false` for visible browser execution. The sample config defaults to headless for CI friendliness.
- `RetryCount`: configurable retry count used by the framework
- `Credentials`: test accounts for valid and negative scenarios
- `Products`: product names used in the e-commerce tests

## How To Run Locally

1. Restore packages:

```powershell
dotnet restore SeleniumAutomationFramework.csproj
```

2. Build the project:

```powershell
dotnet build SeleniumAutomationFramework.csproj
```

3. Run the tests:

```powershell
dotnet test SeleniumAutomationFramework.csproj --settings .runsettings
```

To run in headless mode, set `"Headless": true` in [`appsettings.json`](/c:/Users/radostin.ignatov/Desktop/E2E-Test-Automation-Framework/appsettings.json).

## Test Coverage

Implemented test scenarios include:

- Valid login
- Invalid login
- Locked-out user negative login
- Empty credentials negative login
- Add product to cart and verify cart content
- Verify cart does not contain an item that was not added

## Reporting And Logs

After execution, generated artifacts are stored under the runtime `Reports` folder:

- Extent HTML report
- Failure screenshots
- Execution log file

TRX test results are also generated under `TestResults`.

## CI Pipeline

The GitHub Actions workflow at [`.github/workflows/dotnet-tests.yml`](/c:/Users/radostin.ignatov/Desktop/E2E-Test-Automation-Framework/.github/workflows/dotnet-tests.yml) performs the following:

1. Checks out the repository
2. Installs .NET 9 SDK
3. Restores NuGet packages
4. Builds the test project
5. Runs the NUnit tests with TRX output
6. Publishes test results and generated report artifacts

## Notes

- The sample framework is structured to be extended with additional page objects, environments, browsers, and pipelines.
- If you want, the next step can be adding support for Firefox, environment-specific config files, or API/database test utilities.
