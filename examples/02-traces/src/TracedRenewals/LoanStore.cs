using System.Collections.Concurrent;

namespace TracedRenewals;

/// <summary>
/// Keeps the loans in memory: one renews quickly, one is refused, and one renews slowly.
/// </summary>
internal sealed class LoanStore
{
    private const int RenewalDays = 14;

    private static readonly DateOnly DueDate = new(year: 2027, month: 3, day: 1);

    private readonly ConcurrentDictionary<string, Loan> _loans = new()
    {
        ["loan-1"] = new Loan("loan-1", BookId: "clean-code", DueDate),
        ["loan-2"] = new Loan("loan-2", BookId: "refactoring", DueDate),
        ["loan-3"] = new Loan("loan-3", BookId: "domain-driven-design", DueDate),
    };

    public Loan? Find(string loanId) => _loans.GetValueOrDefault(loanId);

    public Loan Renew(Loan loan)
    {
        var renewed = loan with { DueDate = loan.DueDate.AddDays(RenewalDays) };
        _loans[loan.Id] = renewed;

        return renewed;
    }
}
