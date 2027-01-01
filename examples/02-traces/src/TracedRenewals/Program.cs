using TracedRenewals;

var builder = WebApplication.CreateBuilder(args);
builder.AddTelemetry();
builder.AddCatalogue();
builder.Services.AddSingleton<LoanStore>();

var app = builder.Build();
app.MapLoanRenewals();
app.Run();
