using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Testing;
using OpenTelemetry.Trace;
using TracedRenewals.Catalogue;

namespace TracedRenewals.Tests;

/// <summary>
/// Runs the loans API and the catalogue API, and keeps the spans they export.
/// </summary>
internal sealed class Library : IDisposable
{
    private readonly SpanRecorder _spans = new();
    private readonly WebApplicationFactory<BusyShelf> _catalogue = new();
    private readonly WebApplicationFactory<LoanStore> _loans;

    public Library()
    {
        // The catalogue listens on a real port: an in-memory one would skip HttpClient's
        // span and the header that carries the trace id.
        _catalogue.UseKestrel(port: 0);
        _catalogue.StartServer();

        _loans = new WebApplicationFactory<LoanStore>().WithWebHostBuilder(builder => builder
            .UseSetting("Catalogue:Address", _catalogue.ClientOptions.BaseAddress.ToString())
            .UseSetting("Catalogue:Timeout", "00:00:01")
            .ConfigureServices(services => services.ConfigureOpenTelemetryTracerProvider(
                tracing => tracing.AddProcessor(_spans))));
        LoansApi = _loans.CreateClient();
    }

    public HttpClient LoansApi { get; }

    /// <summary>The span of the renewal: the only one with a loan id.</summary>
    public Activity GetRenewal() =>
        _spans.WaitFor(span => span.GetTagItem("library.loan.id") is not null).Single();

    /// <summary>The spans of the calls, recorded by the loans API.</summary>
    public IReadOnlyList<Activity> GetCatalogueCalls(int count) =>
        _spans.WaitFor(span => span.Kind is ActivityKind.Client, count);

    /// <summary>The span of the same call, recorded by the catalogue API.</summary>
    public Activity GetCatalogueRequest() =>
        _spans.WaitFor(span => "/books/{bookId}/hold".Equals(span.GetTagItem("http.route")))
            .Single();

    public void Dispose()
    {
        _loans.Dispose();
        _catalogue.Dispose();
    }
}
