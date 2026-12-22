using ExpenseTracker.Web.Components;
using ExpenseTracker.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl configuration is required.");

if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var apiBaseAddress))
{
    throw new InvalidOperationException("ApiBaseUrl must be an absolute URL.");
}

builder.Services.AddHttpClient<ExpenseApiClient>(client =>
    client.BaseAddress = apiBaseAddress);
builder.Services.AddHttpClient<BudgetApiClient>(client =>
    client.BaseAddress = apiBaseAddress);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
