# 01: Count what the framework can't see

A library member says renewing a loan takes forever. Is it only them, or everyone? To answer, the
application needs to have been counting and measuring before the question came up.

A **metric** is a number measured over time: how many, how long, how full. This example
records two metrics about loan renewals. One comes ready-made, and we write the other.

## Try it

You need the [.NET SDK](https://dotnet.microsoft.com/download) 11 or later. From this folder:

```bash
cd src/CountedRenewals
dotnet run --urls http://localhost:5091
```

In another terminal (Bash or PowerShell 7), renew `loan-1` twice and `loan-2` once:

```bash
curl -i -X POST http://localhost:5091/loans/loan-1/renewals
curl -i -X POST http://localhost:5091/loans/loan-1/renewals
curl -i -X POST http://localhost:5091/loans/loan-2/renewals
```

The first two answer `200 OK`. The third answers `409 Conflict`, because another member is
waiting for that book. Within 10 seconds, the application's terminal shows the totals. Among
other lines, you'll find:

```text
Metric Name: library.renewals, Metric Type: LongSum
result: Renewed
Value: 2
result: Refused
Value: 1
```

## The ready-made metric

[Telemetry is set up](src/CountedRenewals/Telemetry.cs) with
[OpenTelemetry](https://opentelemetry.io/docs/what-is-opentelemetry/), an open standard, with
libraries, for producing and sending telemetry:

```csharp
public static void AddTelemetry(this WebApplicationBuilder builder) =>
    builder.Services.AddOpenTelemetry()
        .ConfigureResource(resource => resource.AddService("loans-api"))
        .WithMetrics(metrics => metrics
            .AddAspNetCoreInstrumentation()       // ready-made
            .AddMeter(RenewalCounter.MeterName)   // ours
            .AddConsoleExporter());
```

`AddAspNetCoreInstrumentation` turns on `http.server.request.duration`: how long each endpoint
takes to answer. That's enough to see that renewals got slow, and since when, without
touching the renewal code.

Here the metrics go to the console, so there's nothing to install. [Example 03](../03-logs)
sends them to a place where you can search and draw charts.

## The metric we write

ASP.NET Core knows the status code. It doesn't know what the answer means to the library.
[Our counter](src/CountedRenewals/RenewalCounter.cs) does:

```csharp
// No loan id here: each different value would become a separate series of numbers.
public void Count(RenewalResult result) =>
    _renewals.Add(1, new KeyValuePair<string, object?>("result", result.ToString()));
```

The `result` tag splits the count in two: `Renewed` and `Refused`. Tags are for values with few
options. With the loan id as a tag, a million loans would be a million separate series to store.

## What the tests prove

[The tests](tests/CountedRenewals.Tests/RenewLoanTests.cs) start the real application in memory
and read the metrics it exports. They check that each result is counted separately, and that
the duration is recorded without any code of ours. From this folder:

```bash
dotnet test tests/CountedRenewals.Tests
```

## Limits

A metric is a total. It can say that 5 in every 100 renewals are slow, but it can't show you
one of them. For that you need a trace.

Next: [follow one renewal from the inside](../02-traces).
