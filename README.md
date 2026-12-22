# Expense Tracker

Expense Tracker is a .NET 9 application for recording and reviewing expenses, setting monthly category budgets, and visualizing spending. It was developed for the Microsoft GitHub Copilot Hackathon challenge: [microsoft/CopilotHackathon](https://github.com/microsoft/CopilotHackathon).

## Technology

- .NET 9 and C#
- ASP.NET Core Minimal Web API
- Blazor Web App with Interactive Server rendering
- REST API over HTTP
- Thread-safe in-memory storage
- Chart.js 4.5.1 through JavaScript interoperability
- Bootstrap 5.3.3 and application CSS

## Features

- Create, list, edit, and delete expenses.
- Validate expense amount, category, and description.
- View current-month spending totals and category totals.
- Filter expenses by inclusive start/end dates and search descriptions with case-insensitive partial matching.
- Export all or filtered expenses to CSV, with UTF-8 BOM, CSV escaping, invariant amount formatting, and formula-injection protection.
- Create, update, and delete global monthly category budgets.
- View budget spending, remaining amount, usage percentage, progress bar, and status:
  - **Normal:** below 80%
  - **Warning:** 80% to below 100%
  - **Reached:** exactly 100%
  - **Exceeded:** above 100%
- View current-month category distribution and daily spending trend charts.
- Responsive dashboard, form validation, loading states, empty states, confirmation prompts, and success/error notifications.

Supported expense and budget categories are Food, Transport, Entertainment, Shopping, and Bills.

## Architecture

The solution contains two independent ASP.NET Core applications:

- **ExpenseTracker.Api** exposes REST endpoints and keeps expenses and budgets in singleton, thread-safe in-memory services. Budget status is calculated from current-calendar-month expenses when requested.
- **ExpenseTracker.Web** is a Blazor Interactive Server application. Typed `ExpenseApiClient` and `BudgetApiClient` services call the API over HTTP using the configured `ApiBaseUrl`. Chart.js rendering is in a reusable JavaScript module under `wwwroot/js`.

The Blazor server makes API calls; the frontend does not reference the API project directly.

## Project structure

```text
ExpenseTrackerHackathon/
├── .gitignore
├── README.md
├── chat.md
├── ExpenseTrackerHackathon.sln
└── src/
    ├── ExpenseTracker.Api/
    │   ├── Endpoints/
    │   ├── Models/
    │   ├── Services/
    │   ├── appsettings*.json
    │   └── ExpenseTracker.Api.csproj
    └── ExpenseTracker.Web/
        ├── Components/
        │   ├── Pages/Home.razor
        │   └── SpendingAnalytics.razor
        ├── Services/
        ├── wwwroot/
        │   ├── js/
        │   └── app.css
        ├── appsettings*.json
        └── ExpenseTracker.Web.csproj
```

## Prerequisites

- .NET 9 SDK.
- A modern browser.
- Internet access for the Bootstrap and Chart.js CDN resources.

No database or third-party service is required for application data.

## Restore and build

From the solution root:

```powershell
dotnet restore .\ExpenseTrackerHackathon.sln
dotnet build .\ExpenseTrackerHackathon.sln
```

There is currently no automated test project in the solution. See [Testing and validation](#testing-and-validation) for the available checks and suggested manual API/UI flows.

## Run locally

Start the API and frontend in separate terminals from the solution root.

**Terminal 1 — API** (default URL: `http://localhost:5051`):

```powershell
dotnet run --project .\src\ExpenseTracker.Api\ExpenseTracker.Api.csproj
```

**Terminal 2 — Blazor frontend** (default URL: `http://localhost:5203`):

```powershell
dotnet run --project .\src\ExpenseTracker.Web\ExpenseTracker.Web.csproj
```

Open [http://localhost:5203](http://localhost:5203). The API can be checked at [http://localhost:5051/api/expenses](http://localhost:5051/api/expenses).

The default development CORS origin is configured in `src/ExpenseTracker.Api/appsettings.Development.json` as `http://localhost:5203`. If you change the development frontend origin, update `Cors:AllowedOrigins` in that file as well.

## API configuration

The frontend reads the absolute API URL from `ApiBaseUrl` in `src/ExpenseTracker.Web/appsettings.json`. The checked-in development value is:

```json
{
  "ApiBaseUrl": "http://localhost:5051/"
}
```

Keep the trailing slash when overriding the URL. For a PowerShell session, an environment variable can override the JSON setting:

```powershell
$env:ApiBaseUrl = "http://localhost:5051/"
dotnet run --project .\src\ExpenseTracker.Web\ExpenseTracker.Web.csproj
```

The Web application fails at startup if `ApiBaseUrl` is missing or is not an absolute URI.

## API endpoints

### Expenses

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/expenses` | List expenses, newest date first. Optional `startDate`, `endDate` (`yyyy-MM-dd`, inclusive), and `search` query parameters can be combined. |
| `GET` | `/api/expenses/{id}` | Get an expense by GUID. |
| `POST` | `/api/expenses` | Create an expense; returns `201 Created`. |
| `PUT` | `/api/expenses/{id}` | Update an expense while preserving its ID. |
| `DELETE` | `/api/expenses/{id}` | Delete an expense. |
| `GET` | `/api/expenses/summary` | Current-calendar-month total and category totals. |
| `GET` | `/api/expenses/export` | Download a CSV of all expenses or those matching the same optional filters as the list endpoint. |

Example create request:

```json
{
  "amount": 24.50,
  "category": "Food",
  "date": "2026-12-22",
  "description": "Lunch"
}
```

`date` may be omitted and then defaults to today. Invalid expense data and invalid filter dates/ranges return `400 Bad Request`.

### Budgets

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/budgets` | List configured category budgets. |
| `PUT` | `/api/budgets/{category}` | Create or replace a category budget; returns the saved budget. |
| `DELETE` | `/api/budgets/{category}` | Delete a configured budget; returns `204`, or `404` if no budget exists. |
| `GET` | `/api/budgets/status` | Return configured budgets with current-month spent, remaining, percentage used, and status. |

Example budget request:

```json
{
  "amount": 500
}
```

Budget amounts must be greater than zero, and categories must match one of the supported categories.

## Using the application

1. Add an expense with an amount, category, date, and description.
2. Edit or delete an expense using its row actions; deletion requires confirmation.
3. Use the date and description fields above the expense list, then apply or clear filters. CSV export uses the active filters.
4. Review the monthly totals and charts. Charts use the browser's current month; API summaries and budget calculations use the API host's current calendar month.
5. In **Monthly budgets**, select a category and amount to create or update its limit. The dashboard shows its current usage and status. Delete a budget with the confirmation controls.

## Testing and validation

Restore and compile the complete solution:

```powershell
dotnet restore .\ExpenseTrackerHackathon.sln
dotnet build .\ExpenseTrackerHackathon.sln
```

No automated test project is currently included, so `dotnet test` does not exercise application-specific tests. For manual checks, run both applications and verify:

- Expense create, list, edit, delete, validation, and monthly summary.
- Start-only, end-only, inclusive date-range, partial/case-insensitive search, combined filters, and clearing filters.
- CSV download with and without filters, including empty results.
- Budget create/update/delete, invalid amount/category rejection, and status transitions below 80%, at 80%, at 100%, and above 100%.
- Budget recalculation after expense changes and exclusion of expenses outside the current API-host month.
- Chart rendering and refresh after expense changes.

## Known limitations

- Expenses and budgets are stored only in process memory and are lost when the API restarts. Multiple API instances do not share data.
- Budgets and expenses are global; there is no authentication or per-user separation.
- Bootstrap and Chart.js are loaded from CDNs, so those resources need network access.
- The daily chart uses the browser's local month, while summaries and budget status use the API host's calendar month. These can differ near a month boundary if the browser and server use different time zones.
- The repository currently has no automated test project, authentication, persistence, or production deployment configuration.

## Future improvements

- Add persistent storage and migrations.
- Add authentication and user-scoped expenses/budgets.
- Add automated API, service, and browser tests.
- Bundle frontend dependencies locally and add production hosting/deployment guidance.
