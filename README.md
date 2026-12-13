# FoodTour

<p align="center">
    <img width="250" alt="Index" src="https://github.com/user-attachments/assets/6df708f3-9e01-4f76-8e84-bbffdb7e4f6f" />
    <img width="250" alt="FoodTourCode" src="https://github.com/user-attachments/assets/6c1d8bf0-f20e-4976-a494-a9499db5db07" />
    <img width="250" alt="SupplierVisit" src="https://github.com/user-attachments/assets/8c22b694-8752-42cd-aade-fa379a6ee5dc" />
</p>

FoodTour is a .NET MVC web app used by customers who book tasting tours through third-party booking platforms. After booking, users select the food venues they want to visit and receive a tour map and a QR code for check‑ins. Each supplier scans the QR code to record the visit, enabling a smooth, self‑guided tasting experience.

## Technology Stack

- **Framework**: ASP.NET Core MVC (.NET 11)
- **Language**: C# 15.0
- **Database**: SQL Server with Entity Framework Core
- **Frontend**: Bootstrap 5, Razor Views
- **Build System**: FALLOUT Build Automation
- **CI/CD**: GitHub Actions

## Getting Started

### Prerequisites

- .NET 11 SDK
- SQL Server (LocalDB or full installation)
- Visual Studio 2026 or VS Code
- Fallout global tool (optional)
- Playwright browser binaries for the UI integration test project

The deployment host must have the ASP.NET Core 11 runtime installed. For IIS, install the .NET 11 Hosting Bundle.

### Database Setup

1. Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "FoodTourContext": "Server=(localdb)\\mssqllocaldb;Database=FoodTour;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

2. Apply migrations to create the database.

This solution uses two EF Core contexts:
- `FoodTourContext` for application data
- `DataProtectionKeyContext` for ASP.NET Core data protection keys

On application start-up, pending migrations are applied automatically for both contexts.

If you prefer to apply migrations manually, use the following commands to apply migrations for both contexts:
```bash
dotnet ef database update --project FoodTour/FoodTour.csproj --context FoodTourContext
dotnet ef database update --project FoodTour/FoodTour.csproj --context DataProtectionKeyContext
```

3. Add Sample Data (optional):
Run the SQL scripts in `_Dependencies/Sample_Data/` against your database to populate it.

### Creating Bookings

Bookings can be created in two ways:
- **Via API**: Use the `/api/foodtour/fhwebhook/newbooking` endpoint with the JSON in `_Dependencies/Sample_Data/` to create bookings
- **Sample Data**: Run the `Bookings.sql` script in `_Dependencies/Sample_Data/` to add some sample bookings directly to the database

You will need the email and purchase code from one of the bookings in the database to use the app and test the booking confirmation flow.

### FareHarbor Webhook Key

All three webhook endpoints (`fhwebhook/newbooking`, `fhwebhook/updatebooking` and `fhwebhook/cancelbooking`, under `/api/foodtour/`) require 
the configured key in the `key` query parameter. Missing, blank and incorrect keys return HTTP 401. 
The application refuses to start if `FareHarbor:WebhookKey` is missing or blank.

For local development, store a development-only key in User Secrets:
```powershell
dotnet user-secrets set "FareHarbor:WebhookKey" "<development-key>" --project FoodTour\FoodTour.csproj
```

For hosted environments, supply the key using the `FareHarbor__WebhookKey` environment variable. The deployment pipeline injects this into `web.config` from the `FAREHARBOR_WEBHOOK_KEY` GitHub Actions secret.


API and UI integration hosts supply dummy keys independently of developer or production secrets.

### Running the Application

#### Using Visual Studio
1. Open the solution in Visual Studio
2. Set `FoodTour` as the startup project
3. Press F5 to run

#### Using Command Line
```
cd FoodTour
dotnet run
```

The application will be available at `https://localhost:5001` (or the port specified in launchSettings.json).

### Email Settings

FoodTour sends booking confirmation emails via SMTP using the `EmailSettings` configuration section.

For local development, `EmailSettings` are configured in `FoodTour/appsettings.Development.json`. 
You can use a local SMTP server such as `smtp4dev` to view emails without sending them externally.

If email sending fails (or SMTP is not configured), the booking will still be saved and the user will still be taken to the booking confirmation page, but a warning message will be shown.

### Running Unit Tests

Unit tests are located in the `FoodTour.Test` project. To run them, use the following command:
```
dotnet run --project FoodTour.Test\FoodTour.Test.csproj
```

### Running SMTP Integration Tests

SMTP integration tests are located in `FoodTour.ITest`. Each test uses fresh settings and an isolated loopback SMTP server on a dynamically allocated port; no external mail server or credentials are required.

```
dotnet run --project FoodTour.ITest\FoodTour.ITest.csproj
```

These tests cover connection rejection, missing passwords, authentication rejection and sending without a sender display name. Input-validation tests remain in `FoodTour.Test`.

### Running UI Integration Tests

Browser-driven UI integration tests are located in the `FoodTour.ITest.UI` project. These tests host the MVC application on a real localhost port, create an isolated LocalDB database for each run, apply migrations automatically, seed deterministic test data, and replace the real email sender with a test double so no external emails are sent.

Install the Playwright browser binaries the first time you run the suite:
```
pwsh .\FoodTour.ITest.UI\bin\Debug\net11.0\playwright.ps1 install chromium
```

Then run the UI integration tests with:
```
dotnet run --project FoodTour.ITest.UI\FoodTour.ITest.UI.csproj
```

The UI test database is created with a unique name for each run and deleted during fixture disposal, so local runs should not leave seeded test databases behind.

Default UI test settings live in `FoodTour.ITest.UI\appsettings.UiTests.json`.

By default the UI suite uses LocalDB. To override the JSON defaults for another environment without changing the tests, set the optional environment variables below before running the suite:
```
$env:UiTests__Database__DatabaseNamePrefix = "FoodTourITests_"
$env:UiTests__Database__SqlServerConnectionStringTemplate = "Server=localhost,1433;Database={0};User Id=sa;Password=Your_password123;TrustServerCertificate=True;MultipleActiveResultSets=True"
$env:UiTests__EmailSettings__Host = "smtp4dev"
$env:UiTests__EmailSettings__Port = "25"
```

The SQL Server connection string template must include `{0}` so the fixture can inject a unique database name for each run.

### Running API Integration Tests

HTTP-driven API integration tests are located in the `FoodTour.ITest.API` project. These tests host the MVC application with ASP.NET Core test infrastructure, create an isolated LocalDB database for each run, apply migrations automatically, seed deterministic test data, replace the real email sender with a test double, and exercise the real HTTP endpoints for `FoodTourApiController` and active MVC flows including `HomeController.SupplierVisit`.

Run the API integration tests with:
```
dotnet run --project FoodTour.ITest.API\FoodTour.ITest.API.csproj
```

The API test database is created with a unique name for each run and deleted during fixture disposal, so local runs should not leave seeded test databases behind.

Default API test settings live in `FoodTour.ITest.API\appsettings.ApiTests.json`.

By default the API suite uses LocalDB. To override the JSON defaults for another environment without changing the tests, set the optional environment variables below before running the suite:
```
$env:ApiTests__Database__DatabaseNamePrefix = "FoodTourApiITests_"
$env:ApiTests__Database__SqlServerConnectionStringTemplate = "Server=localhost,1433;Database={0};User Id=sa;Password=Your_password123;TrustServerCertificate=True;MultipleActiveResultSets=True"
$env:ApiTests__EmailSettings__Host = "smtp4dev"
$env:ApiTests__EmailSettings__Port = "25"
```

The SQL Server connection string template must include `{0}` so the fixture can inject a unique database name for each run.

## Admin Section

The application includes a protected admin area at `/Admin`, accessible only to users whose Google account email is on the whitelist. 
The admin area allows authorised users to view a dashboard with booking and visit summaries, manage bookings, mark supplier reimbursements, and manage suppliers.

### Allowed Emails

The whitelist is configured in `appsettings.json` under `AdminSettings:AllowedEmails`:

```json
{
  "AdminSettings": {
    "AllowedEmails": [ "you@example.com" ]
  }
}
```

For local development, set the exact Google email address you will sign in with using user secrets:
```powershell
dotnet user-secrets set "AdminSettings:AllowedEmails:0" "<your-google-email>" --project FoodTour\FoodTour.csproj
```

Restart the application after changing the allowed email address, then sign in again.

### Google OAuth Credentials

#### Local Development

Store Google OAuth credentials (Client ID and Secret) using .NET user secrets (the `UserSecretsId` is already configured in `FoodTour.csproj`):

```
dotnet user-secrets set "Authentication:Google:ClientId" "YOUR_CLIENT_ID" --project FoodTour/FoodTour.csproj
dotnet user-secrets set "Authentication:Google:ClientSecret" "YOUR_CLIENT_SECRET" --project FoodTour/FoodTour.csproj
```

Register `https://localhost:PORT/signin-google` as an authorised redirect URI in your Google Cloud Console OAuth app.

#### Hosted Environments

Credentials are injected into `web.config` automatically by the `PatchWebConfig` pipeline step during deployment — you do not need to edit `web.config` manually.

For GitHub Actions deployments, add the credentials as repository secrets (**Settings → Secrets and variables → Actions**):
- Development: `GOOGLE_CLIENT_ID`, `GOOGLE_CLIENT_SECRET`
- Production: `GOOGLE_CLIENT_ID_PROD`, `GOOGLE_CLIENT_SECRET_PROD`

For local deployments, add them to the pipeline user secrets (see the CI/CD section below).

Add your hosted URL (e.g. `https://yourdomain.com/signin-google`) as an additional authorised redirect URI in your Google Cloud Console OAuth app.
Use a separate Google OAuth app for production to keep audit logs clean.

## CI/CD

The project uses FALLOUT for build automation. The build CI pipeline is set to run as the default.

To run the CI pipeline locally using FALLOUT, use the following commands based on your operating system:

```
# Windows
.\build.cmd 

# Linux/macOS
./build.sh 

# Using Fallout global tool
fallout
```

To run the CD pipeline locally with the Fallout global tool, add `FtpHost`, `FtpUser`, `FtpPassword`, `GoogleClientId`, `GoogleClientSecret`, and `FareHarborWebhookKey` to the pipeline user secrets:
```
dotnet user-secrets set "FtpHost" "YOUR_FTP_HOST" --project FoodTour.Pipeline/FoodTour.Pipeline.csproj
dotnet user-secrets set "FtpUser" "YOUR_FTP_USER" --project FoodTour.Pipeline/FoodTour.Pipeline.csproj
dotnet user-secrets set "FtpPassword" "YOUR_FTP_PASSWORD" --project FoodTour.Pipeline/FoodTour.Pipeline.csproj
dotnet user-secrets set "GoogleClientId" "YOUR_CLIENT_ID" --project FoodTour.Pipeline/FoodTour.Pipeline.csproj
dotnet user-secrets set "GoogleClientSecret" "YOUR_CLIENT_SECRET" --project FoodTour.Pipeline/FoodTour.Pipeline.csproj
dotnet user-secrets set "FareHarborWebhookKey" "<deployment-webhook-key>" --project FoodTour.Pipeline\FoodTour.Pipeline.csproj
```

Local deployment is disabled by default (`IsLocalDeployEnabled = false` in `Parameters.cs`) to prevent accidental deploys. To enable it temporarily, set it to `true` before running:
```
fallout Release
```

> **Remember to revert `IsLocalDeployEnabled` to `false` after a local deploy.**

The project uses GitHub Actions for continuous integration and continuous deployment.
The CD pipeline is configured to deploy to the development environment.
The release pipeline is configured to deploy to the production environment.
