using ExpenseTracker.Api.Endpoints;
using ExpenseTracker.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ExpenseService>();
builder.Services.AddSingleton<BudgetService>();

if (builder.Environment.IsDevelopment())
{
    var allowedOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>();

    if (allowedOrigins is not { Length: > 0 })
    {
        throw new InvalidOperationException(
            "Cors:AllowedOrigins must contain at least one development origin.");
    }

    builder.Services.AddCors(options =>
        options.AddPolicy("DevelopmentFrontend", policy =>
            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()));
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors("DevelopmentFrontend");
}

app.MapExpenseEndpoints();
app.MapBudgetEndpoints();

app.Run();
