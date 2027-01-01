namespace LoggedRenewals;

/// <summary>
/// Asks the catalogue API about a book, and asks again when it takes too long to answer.
/// </summary>
internal sealed class CatalogueClient
{
    private const int MaxAttempts = 3;

    private readonly HttpClient _http;
    private readonly ILogger<CatalogueClient> _logger;

    public CatalogueClient(HttpClient http, ILogger<CatalogueClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<bool> HasHoldAsync(string bookId)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await _http.GetFromJsonAsync<bool>($"/books/{bookId}/hold");
            }
            catch (TaskCanceledException) when (attempt < MaxAttempts)
            {
                LogRetry(attempt + 1);
            }
        }
    }

    // The values are named, so the backend can search by them. There's no trace id here:
    // OpenTelemetry adds it.
    private void LogRetry(int attempt) =>
        _logger.LogWarning(
            "Catalogue timed out after {Seconds} s. "
            + "Trying again (attempt {Attempt} of {Max}).",
            _http.Timeout.TotalSeconds, attempt, MaxAttempts);
}
