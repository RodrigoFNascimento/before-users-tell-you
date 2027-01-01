using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace TracedRenewals;

internal static class Telemetry
{
    public static void AddTelemetry(this WebApplicationBuilder builder) =>
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("loans-api"))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()   // a span per request received
                .AddHttpClientInstrumentation()   // a span per call to another service
                .AddConsoleExporter());
}
