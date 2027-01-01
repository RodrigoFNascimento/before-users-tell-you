namespace LoggedRenewals.Catalogue;

internal static class Holds
{
    private static readonly HashSet<string> BooksOnHold = ["refactoring"];

    public static void MapHolds(this IEndpointRouteBuilder app) =>
        app.MapGet("/books/{bookId}/hold", HasHold);

    private static async Task<bool> HasHold(
        string bookId, BusyShelf shelf, CancellationToken cancellationToken)
    {
        await shelf.WaitAsync(bookId, cancellationToken);

        return BooksOnHold.Contains(bookId);
    }
}
