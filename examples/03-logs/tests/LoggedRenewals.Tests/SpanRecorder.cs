using System.Collections.Concurrent;
using System.Diagnostics;
using OpenTelemetry;

namespace LoggedRenewals.Tests;

/// <summary>
/// Keeps every span that ends. A request's span ends just after its response is sent, so the
/// tests wait for the spans they look for.
/// </summary>
internal sealed class SpanRecorder : BaseProcessor<Activity>
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(10);

    private readonly ConcurrentQueue<Activity> _spans = new();

    public override void OnEnd(Activity data) => _spans.Enqueue(data);

    public IReadOnlyList<Activity> WaitFor(Func<Activity, bool> condition, int count = 1)
    {
        SpinWait.SpinUntil(() => _spans.Count(condition) >= count, Patience);

        return [.. _spans.Where(condition)];
    }
}
