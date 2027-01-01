namespace TracedRenewals.Tests;

public class RenewLoanTests
{
    [Fact]
    public async Task RenewLoan_WhenCatalogueTimesOutTwice_ShouldShowThreeCallsInOneTrace()
    {
        // Arrange
        using var library = new Library();

        // Act
        var response = await library.LoansApi.PostAsync("/loans/loan-3/renewals", content: null);

        // Assert
        response.EnsureSuccessStatusCode();
        var renewal = library.GetRenewal();
        var calls = library.GetCatalogueCalls(count: 3);
        Assert.Equal(3, calls.Count);
        Assert.All(calls, call => Assert.Equal(renewal.TraceId, call.TraceId));
        Assert.All(calls, call => Assert.Equal(renewal.SpanId, call.ParentSpanId));
    }

    [Fact]
    public async Task RenewLoan_WhenLoanIsRenewed_ShouldPutLoanIdOnSpan()
    {
        // Arrange
        using var library = new Library();

        // Act
        await library.LoansApi.PostAsync("/loans/loan-1/renewals", content: null);

        // Assert
        Assert.Equal("loan-1", library.GetRenewal().GetTagItem("library.loan.id"));
    }

    [Fact]
    public async Task RenewLoan_WhenCallerSendsNoTraceId_ShouldCreateOne()
    {
        // Arrange
        using var library = new Library();

        // Act
        await library.LoansApi.PostAsync("/loans/loan-1/renewals", content: null);

        // Assert
        var renewal = library.GetRenewal();
        Assert.NotEqual(default, renewal.TraceId);
        Assert.Equal(default, renewal.ParentSpanId);
    }

    [Fact]
    public async Task RenewLoan_WhenCallerSendsTraceId_ShouldUseItInEveryComponent()
    {
        // Arrange
        const string TraceId = "0af7651916cd43dd8448eb211c80319c";
        using var library = new Library();
        var request = new HttpRequestMessage(HttpMethod.Post, "/loans/loan-1/renewals");
        request.Headers.Add("traceparent", $"00-{TraceId}-b7ad6b7169203331-01");

        // Act
        await library.LoansApi.SendAsync(request);

        // Assert
        Assert.Equal(TraceId, library.GetRenewal().TraceId.ToHexString());
        Assert.Equal(TraceId, library.GetCatalogueRequest().TraceId.ToHexString());
    }
}
