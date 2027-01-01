using OpenTelemetry.Metrics;

namespace CountedRenewals.Tests;

public class RenewLoanTests
{
    [Fact]
    public async Task RenewLoan_WhenLoansAreRenewedAndRefused_ShouldCountEachResult()
    {
        // Arrange
        using var app = new LoansApp();
        var client = app.CreateClient();

        // Act
        await client.PostAsync("/loans/loan-1/renewals", content: null);
        await client.PostAsync("/loans/loan-1/renewals", content: null);
        await client.PostAsync("/loans/loan-2/renewals", content: null);

        // Assert
        var renewals = app.GetMetric("library.renewals");
        Assert.Equal(2, CountOf(renewals, "Renewed"));
        Assert.Equal(1, CountOf(renewals, "Refused"));
    }

    [Fact]
    public async Task RenewLoan_WhenRequestEnds_ShouldHaveItsDurationRecorded()
    {
        // Arrange
        using var app = new LoansApp();
        var client = app.CreateClient();

        // Act
        await client.PostAsync("/loans/loan-1/renewals", content: null);

        // Assert
        var durations = app.GetMetric("http.server.request.duration");
        var point = Assert.Single(durations.MetricPoints);
        Assert.Equal("/loans/{loanId}/renewals", TagOf(point, "http.route"));
        Assert.Equal(1, point.GetHistogramCount());
    }

    private static long CountOf(MetricSnapshot metric, string result) =>
        metric.MetricPoints
            .Single(point => TagOf(point, "result") is string value && value == result)
            .GetSumLong();

    private static object? TagOf(MetricPoint point, string key)
    {
        foreach (var tag in point.Tags)
        {
            if (tag.Key == key)
            {
                return tag.Value;
            }
        }

        return null;
    }
}
