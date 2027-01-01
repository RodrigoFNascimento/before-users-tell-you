namespace TracedRenewals.Catalogue;

/// <summary>
/// The problem in the story, made repeatable: two in every three questions about one book take
/// far too long to answer.
/// </summary>
internal sealed class BusyShelf
{
    private const string BusyBook = "domain-driven-design";

    private static readonly TimeSpan Usual = TimeSpan.FromMilliseconds(150);
    private static readonly TimeSpan FarTooLong = TimeSpan.FromSeconds(30);

    private int _questions;

    public Task WaitAsync(string bookId, CancellationToken cancellationToken)
    {
        var isBusy = bookId == BusyBook && Interlocked.Increment(ref _questions) % 3 != 0;

        return Task.Delay(isBusy ? FarTooLong : Usual, cancellationToken);
    }
}
