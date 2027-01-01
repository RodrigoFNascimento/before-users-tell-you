using CountedRenewals;

var builder = WebApplication.CreateBuilder(args);
builder.AddTelemetry();
builder.Services.AddSingleton<LoanStore>();
builder.Services.AddSingleton<RenewalCounter>();

var app = builder.Build();
app.MapLoanRenewals();
app.Run();
