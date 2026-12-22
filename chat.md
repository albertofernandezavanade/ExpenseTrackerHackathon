# GitHub Copilot development prompts

This log records concise excerpts from the development prompts in this conversation. Quotation marks identify wording taken from the prompts; ellipses indicate omitted requirements, not additional prompts. No separate raw chat transcript is stored in the workspace.

## 1. Initial .NET 9 solution setup

> “We are starting a new GitHub Copilot Hackathon challenge: Expense Tracker. Project name: ExpenseTrackerHackathon. Create a new .NET 9 solution from scratch…”

The request specified an ASP.NET Core Web API, Blazor Web App, HTTP API communication, local run configuration, a .NET/VS Code `.gitignore`, and a successful solution build. It explicitly excluded expense features, a database, sample data, and Git initialization/publication.

## 2. Expense REST API implementation

> “Continue developing ExpenseTrackerHackathon… Implement the backend expense management functionality in the existing ExpenseTracker.Api project.”

The requested scope covered the expense model, singleton thread-safe in-memory service, CRUD and monthly summary endpoints, predefined categories, validation, and API build verification.

## 3. Blazor frontend implementation

> “Now implement the frontend in the existing ExpenseTracker.Web Blazor project.”

The request called for the responsive dashboard and validated add/list/delete flows, typed HTTP client, configured API URL, development-only CORS, loading and notifications, and preservation of the backend contracts.

## 4. Chart.js spending analytics

> “Now implement spending visualization using Chart.js.”

The requested charts were monthly spending by category and daily spending trend, rendered with a reusable JavaScript module and Blazor JS interop, with responsive behavior and chart instance cleanup.

## 5. Expense editing

> “Implement the Edit Expenses bonus feature.”

The request added `PUT /api/expenses/{id}` and an edit/save/cancel UI flow, while preserving the original expense ID and refreshing summaries and charts.

## 6. Date filtering and description search

> “Implement two bonus features: 1. Date Filtering 2. Expense Search.”

The prompt specified inclusive optional date bounds, case-insensitive partial description search, combined filters, validation, and frontend filter controls. It also required analytics and summaries to remain unfiltered.

## 7. CSV export

> “Implement the Export Expenses to CSV bonus feature.”

The request added filtered CSV export with UTF-8 BOM, correct escaping and invariant formatting, formula-injection protection, plus a safe Blazor browser download.

## 8. Monthly budget limits

> “Implement the Monthly Budget Limits bonus feature.”

The request specified global in-memory category budgets, CRUD/status endpoints, current-month usage thresholds, and a dashboard form with status, progress, confirmation, and automatic refresh after expense and budget changes.

## 9. Final documentation and validation

> “Finalize the ExpenseTrackerHackathon project.”

The final request asked for a root README and this prompt log, a complete `.gitignore`, restore/build/test and implementation checks, secret/binary checks, and Git status/branch/remote inspection. It explicitly prohibited Git initialization, commits, pushes, or publication.
