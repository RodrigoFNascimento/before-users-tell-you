namespace TracedRenewals;

/// <summary>
/// Asks the catalogue API about a book, and asks again when it takes too long to answer.
/// </summary>
internal sealed class CatalogueClient
{
    private const int MaxAttempts = 3;

    private readonly HttpClient _http;

    public CatalogueClient(HttpClient http) => _http = http;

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
                // Timed out. Nobody finds out: the loop just asks again.
            }
        }
    }
}
