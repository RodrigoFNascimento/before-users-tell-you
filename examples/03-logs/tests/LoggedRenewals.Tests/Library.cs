using System.Diagnostics;
using LoggedRenewals.Catalogue;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;

namespace LoggedRenewals.Tests;

/// <summary>
/// Runs the loans API and the catalogue API, and keeps the spans and logs they export.
/// </summary>
internal sealed class Library : IDisposable
{
    private readonly SpanRecorder _spans = new();
    private readonly List<LogRecord> _logs = [];
    private readonly WebApplicationFactory<BusyShelf> _catalogue;
    private readonly WebApplicationFactory<LoanStore> _loans;

    public Library()
    {
        // There's no collector in the tests, so both APIs give up on it quickly (milliseconds).
        //
        // The catalogue listens on a real port: an in-memory one would skip HttpClient's
        // span and the header that carries the trace id.
        _catalogue = new WebApplicationFactory<BusyShelf>().WithWebHostBuilder(builder => builder
            .UseSetting("OTEL_EXPORTER_OTLP_TIMEOUT", "100"));
        _catalogue.UseKestrel(port: 0);
        _catalogue.StartServer();

        _loans = new WebApplicationFactory<LoanStore>().WithWebHostBuilder(builder => builder
            .UseSetting("Catalogue:Address", _catalogue.ClientOptions.BaseAddress.ToString())
            .UseSetting("Catalogue:Timeout", "00:00:01")
            .UseSetting("OTEL_EXPORTER_OTLP_TIMEOUT", "100")
            .ConfigureServices(services => services
                .ConfigureOpenTelemetryTracerProvider(
                    tracing => tracing.AddProcessor(_spans))
                .ConfigureOpenTelemetryLoggerProvider(
                    logs => logs.AddInMemoryExporter(_logs))));
        LoansApi = _loans.CreateClient();
    }

    public HttpClient LoansApi { get; }

    /// <summary>The trace id of the renewal of a loan, found by the loan id on its span.</summary>
    public ActivityTraceId GetTraceId(string loanId) =>
        _spans.WaitFor(span => loanId.Equals(span.GetTagItem("library.loan.id")))
            .Single().TraceId;

    /// <summary>What's left after filtering all the logs by one trace id.</summary>
    public IReadOnlyList<LogRecord> GetLogs(ActivityTraceId traceId) =>
        [.. _logs.Where(log => log.TraceId == traceId)];

    public void Dispose()
    {
        _loans.Dispose();
        _catalogue.Dispose();
    }
}
