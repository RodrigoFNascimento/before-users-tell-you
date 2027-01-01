namespace LoggedRenewals.Tests;

public class RenewLoanTests
{
    [Fact]
    public async Task RenewLoan_WhenCatalogueTimesOutTwice_ShouldFindBothRetriesByTraceId()
    {
        // Arrange
        using var library = new Library();

        // Act
        var response = await library.LoansApi.PostAsync("/loans/loan-3/renewals", content: null);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Collection(
            library.GetLogs(library.GetTraceId("loan-3")),
            log => Assert.EndsWith("(attempt 2 of 3).", log.FormattedMessage),
            log => Assert.EndsWith("(attempt 3 of 3).", log.FormattedMessage));
    }

    [Fact]
    public async Task RenewLoan_WhenCatalogueAnswersInTime_ShouldLogNoRetry()
    {
        // Arrange
        using var library = new Library();

        // Act
        var response = await library.LoansApi.PostAsync("/loans/loan-1/renewals", content: null);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Empty(library.GetLogs(library.GetTraceId("loan-1")));
    }
}
