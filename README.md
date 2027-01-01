# Before Your Users Tell You

*What telemetry says about your application*

Your application should tell you something is wrong before your users do, and show you where to
look. This talk follows one slow request in a public library's app, from a user's complaint to
its cause. **Metrics** say that something is wrong, **traces** say where, and **logs** say why.
Then it covers what makes that possible: **OpenTelemetry**, which produces the data, the
**collector** that delivers it, and the **observability backend** that stores it. It ends with
what should alert the team: what users feel, not every number that moves.

**Read the article:** [English](https://rodrigofnascimento.github.io/before-users-tell-you/en/) · [Português (BR)](https://rodrigofnascimento.github.io/before-users-tell-you/pt-br/)<br>
**Slides (pt-BR):** [rodrigofnascimento.github.io/before-users-tell-you/slides](https://rodrigofnascimento.github.io/before-users-tell-you/slides/)

## Examples

| Example | What it shows | Run |
|---|---|---|
| [01-metrics](examples/01-metrics) | A metric only your domain can provide: renewals, counted by result | `dotnet test examples/01-metrics/tests/CountedRenewals.Tests` |
| [02-traces](examples/02-traces) | One trace across two APIs, and who creates the trace id | `dotnet test examples/02-traces/tests/TracedRenewals.Tests` |
| [03-logs](examples/03-logs) | Logs that carry the trace id, and the whole story running with Docker Compose | `dotnet test examples/03-logs/tests/LoggedRenewals.Tests` |

Each example's README is a tutorial you can follow without opening the code. Start with 01.

Run everything:

```bash
dotnet test examples/Examples.slnx
```

Requires the [.NET SDK](https://dotnet.microsoft.com/download) 11 or later.
Docker is optional: only the Compose setup in example 03 needs it.

## Repository layout

```
examples/   working .NET code shown in the talk, with tests
slides/     Slidev deck (pt-BR). From the repo root: `npm install`, then `npm run slides`
article/    the article (EN + pt-BR). From the repo root: `npm run article`
```

## References
- OpenTelemetry, [Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/): short definitions of telemetry, metrics, traces and logs
- W3C, [Trace Context](https://www.w3.org/TR/trace-context/): the standard behind the `traceparent` header
- OpenTelemetry, [Baggage](https://opentelemetry.io/docs/concepts/signals/baggage/): your own data travelling with the request, and its risks
- OpenTelemetry, [Collector](https://opentelemetry.io/docs/collector/): what it does, and when to use one
- Google, [Monitoring Distributed Systems](https://sre.google/sre-book/monitoring-distributed-systems/): the chapter on symptoms, causes and alerts
- Microsoft, [.NET observability with OpenTelemetry](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel): the .NET side, step by step

## License

- **Code** (`examples/`, build scripts): [MIT](LICENSE).
- **Article and slides** (`article/`, `slides/`): [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
  You can share and adapt them if you credit the author.

---

Made by [Rodrigo Nascimento](https://github.com/RodrigoFNascimento).
