using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Metrics;

namespace CountedRenewals.Tests;

/// <summary>
/// Runs the real app in memory and keeps the metrics it exports.
/// </summary>
internal sealed class LoansApp : WebApplicationFactory<Program>
{
    private readonly List<MetricSnapshot> _metrics = [];

    public MetricSnapshot GetMetric(string name)
    {
        // Metrics are exported from time to time. Don't wait for the next one.
        Services.GetRequiredService<MeterProvider>().ForceFlush();

        return _metrics.Last(metric => metric.Name == name);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.ConfigureServices(services => services.ConfigureOpenTelemetryMeterProvider(
            metrics => metrics.AddInMemoryExporter(_metrics)));
}
