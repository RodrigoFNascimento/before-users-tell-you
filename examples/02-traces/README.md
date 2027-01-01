# 02: Follow one renewal from the inside

The metrics say some renewals take more than 4 seconds. A renewal does several things. Which
one is slow?

A **trace** is the path of one request, from start to finish. It's made of **spans**: each span
is one step, with a name, a start and a duration. A span can have a **parent**, the step it
happened inside.

This example has two applications. The loans API renews loans. Before each renewal, it asks the
catalogue API whether another member is waiting for the book.

## Try it

You need the [.NET SDK](https://dotnet.microsoft.com/download) 11 or later. From this folder,
start each application in its own terminal:

```bash
dotnet run --project src/TracedRenewals.Catalogue --urls http://localhost:5092
```

```bash
dotnet run --project src/TracedRenewals --urls http://localhost:5093
```

In a third terminal (Bash or PowerShell 7), renew a normal loan and then the slow one:

```bash
curl -X POST http://localhost:5093/loans/loan-1/renewals
curl -X POST http://localhost:5093/loans/loan-3/renewals
```

Both work, but the second takes over 4 seconds. Now look at the spans
in the loans API's terminal. For `loan-3` there are four, all with the same `TraceId`:

```text
POST /loans/{loanId}/renewals   4.18 s
  GET (catalogue)               2.0 s
  GET (catalogue)               2.0 s
  GET (catalogue)               0.16 s
```

(This is a summary. The console prints each span as a block of text, and the parent last, because
it's the last to end.)

We expected one call to the catalogue, and there are three. That's where the time goes.

## Where the spans come from

[Two lines](src/TracedRenewals/Telemetry.cs) create all of them:

```csharp
.WithTracing(tracing => tracing
    .AddAspNetCoreInstrumentation()   // a span per request received
    .AddHttpClientInstrumentation()   // a span per call to another service
    .AddConsoleExporter());
```

[The endpoint](src/TracedRenewals/LoanRenewals.cs) adds what only the library knows, so you can find
this renewal later:

```csharp
// .NET calls a span an Activity. This one is the request's, created by ASP.NET Core.
Activity.Current?.SetTag("library.loan.id", loanId);
```

An id is fine here, unlike on a metric, because each span is stored on its own. Keep personal
data out of it: many people can read telemetry.

## Who creates the trace id

Look at the catalogue API's terminal. Its spans have the same `TraceId` as the loans API's. The
rule is the same for every component: **got an id? Use it. Didn't get one? Create it.**

1. `curl` sends no id, so the loans API creates one.
2. When the loans API calls the catalogue, `HttpClient` adds a header with the id.
3. The catalogue finds the header and uses that id.

The header is called `traceparent`, and it's a
[W3C standard](https://www.w3.org/TR/trace-context/), so it works between different languages and
tools. Send one yourself, as an instrumented website or app would:

```bash
curl -X POST http://localhost:5093/loans/loan-1/renewals -H "traceparent: 00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01"
```

The second part, `0af7…319c`, is the trace id. Both applications now print it on their spans,
instead of creating their own.

A database or a Redis usually doesn't create spans. The application that calls it records the
call as a span of its own, in the same trace.

## What the tests prove

[The tests](tests/TracedRenewals.Tests/RenewLoanTests.cs) run both applications and read the spans:

- a slow renewal has three calls to the catalogue, in one trace, inside the renewal;
- the loan id is on the renewal's span;
- without a trace id, the loans API creates one;
- with a trace id, both applications use it.

From this folder:

```bash
dotnet test tests/TracedRenewals.Tests
```

## Limits

The trace shows three calls, but not why there are three. The code that repeats them
[says nothing about it](src/TracedRenewals/CatalogueClient.cs).

Next: [the logs that say why](../03-logs).
