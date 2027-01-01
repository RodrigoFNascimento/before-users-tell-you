# 03: The logs that say why

The trace of a slow renewal shows three calls to the catalogue. Our code asks only once. Why
three?

A **log** is a record of something that happened, with the time and the details. This example
logs each retry, and each log carries the id of the trace it belongs to. That id takes you
from one slow renewal to exactly its own logs.

It's also the complete example: metrics, traces and logs, sent to a place where you can
search them.

## The log

[The catalogue client](src/LoggedRenewals/CatalogueClient.cs) gives up on a call after 2 seconds
and tries again, up to 3 times. Now it says so:

```csharp
// The values are named, so the backend can search by them. There's no trace id here:
// OpenTelemetry adds it.
private void LogRetry(int attempt) =>
    _logger.LogWarning(
        "Catalogue timed out after {Seconds} s. "
        + "Trying again (attempt {Attempt} of {Max}).",
        _http.Timeout.TotalSeconds, attempt, MaxAttempts);
```

It's the same `ILogger` as always. [The setup](src/LoggedRenewals/Telemetry.cs) gains
`.WithLogging(...)`, and OpenTelemetry adds the trace id to every log written during a request.

## See it all together

You need [Docker](https://docs.docker.com/get-started/get-docker/). From this folder:

```bash
docker compose up --build
```

[The Compose file](compose.yaml) starts five things:

| Service | What it does |
|---|---|
| `loans-api` | Renews loans |
| `catalogue-api` | Says whether another member is waiting for a book |
| `collector` | Receives the telemetry of both APIs and passes it on |
| `backend` | Stores the telemetry and lets you search it |
| `members` | Renews loans all the time; 5 in every 100 are slow |

The APIs only know the collector's address. To change the backend, you change
[the collector's configuration](collector.yaml) and leave the APIs as they are.

Wait about five minutes: metrics are sent once a minute, and a chart needs a few of them. Then
open <http://localhost:3000>. It's Grafana, the screen of the
backend. Go to **Explore** and answer the three questions:

1. **Is it really happening?** Choose **Prometheus** and ask for the share of renewals that
   took longer than 2.5 seconds:

   ```text
   1 - sum(rate(http_server_request_duration_seconds_bucket{http_route="/loans/{loanId}/renewals", le="2.5"}[5m]))
     / sum(rate(http_server_request_duration_seconds_count{http_route="/loans/{loanId}/renewals"}[5m]))
   ```

   It's about 0.05: 5 in every 100.
2. **Where is the time going?** Choose **Tempo** and search for slow renewals:

   ```text
   { resource.service.name = "loans-api" && span.library.loan.id != "" && duration > 2s }
   ```

   Open one: three calls to the catalogue, and the catalogue's own spans in the same trace. The
   two calls that timed out are marked as errors, although the renewal itself answered 200.
3. **Why?** Copy the trace id, choose **Loki** and filter by it:

   ```text
   {service_name="loans-api"} | trace_id="<the trace id>"
   ```

   Two logs are left, one for each retry.

`docker compose down` stops everything and deletes the telemetry.

## Run it without Docker

`dotnet run` works too, with the same commands as [example 02](../02-traces#try-it) and these
projects: `src/LoggedRenewals.Catalogue` and `src/LoggedRenewals`. The logs show up in the
terminal. The rest of the telemetry has nowhere to go, and the APIs work normally without it.

## What the tests prove

[The tests](tests/LoggedRenewals.Tests/RenewLoanTests.cs) run both APIs, without Docker. They
take the trace id from a slow renewal, filter all the logs by it, and find exactly the two
retries. A normal renewal has none. From this folder:

```bash
dotnet test tests/LoggedRenewals.Tests
```

## Limits

- **The retry is written by hand** so you can read it. In a real application, use a library such as
  [Microsoft.Extensions.Http.Resilience](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience).
- **After the third timeout the renewal fails** with a 500. A real application would answer with
  something more useful.
- **The backend image is for development**, as [its page](https://github.com/grafana/docker-otel-lgtm)
  says. In production, run a backend prepared for it or pay for one.
