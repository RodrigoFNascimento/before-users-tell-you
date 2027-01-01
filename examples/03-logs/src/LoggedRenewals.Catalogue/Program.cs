using LoggedRenewals.Catalogue;

var builder = WebApplication.CreateBuilder(args);
builder.AddTelemetry();
builder.Services.AddSingleton<BusyShelf>();

var app = builder.Build();
app.MapHolds();
app.Run();
