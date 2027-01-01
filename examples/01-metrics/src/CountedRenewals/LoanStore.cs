using System.Collections.Concurrent;

namespace CountedRenewals;

/// <summary>
/// Keeps the loans in memory, starting with one that can be renewed and one that can't.
/// </summary>
internal sealed class LoanStore
{
    private const int RenewalDays = 14;

    private static readonly DateOnly DueDate = new(year: 2027, month: 3, day: 1);

    private readonly HashSet<string> _booksOnHold = ["refactoring"];

    private readonly ConcurrentDictionary<string, Loan> _loans = new()
    {
        ["loan-1"] = new Loan("loan-1", BookId: "clean-code", DueDate),
        ["loan-2"] = new Loan("loan-2", BookId: "refactoring", DueDate),
    };

    public Loan? Find(string loanId) => _loans.GetValueOrDefault(loanId);

    public bool HasHold(string bookId) => _booksOnHold.Contains(bookId);

    public Loan Renew(Loan loan)
    {
        var renewed = loan with { DueDate = loan.DueDate.AddDays(RenewalDays) };
        _loans[loan.Id] = renewed;

        return renewed;
    }
}
