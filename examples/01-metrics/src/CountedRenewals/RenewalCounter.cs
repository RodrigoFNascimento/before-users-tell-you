using System.Diagnostics.Metrics;

namespace CountedRenewals;

/// <summary>
/// Counts renewals by result. ASP.NET Core can't do it for us: it knows the status code, not
/// what the answer means to the library.
/// </summary>
internal sealed class RenewalCounter
{
    public const string MeterName = "Library.Loans";

    private readonly Counter<long> _renewals;

    public RenewalCounter(IMeterFactory meters) =>
        _renewals = meters.Create(MeterName).CreateCounter<long>("library.renewals");

    // No loan id here: each different value would become a separate series of numbers.
    public void Count(RenewalResult result) =>
        _renewals.Add(1, new KeyValuePair<string, object?>("result", result.ToString()));
}
