using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

namespace CountedRenewals;

internal static class Telemetry
{
    public static void AddTelemetry(this WebApplicationBuilder builder) =>
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("loans-api"))
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()       // ready-made
                .AddMeter(RenewalCounter.MeterName)   // ours
                .AddConsoleExporter());
}
