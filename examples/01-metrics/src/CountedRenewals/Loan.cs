namespace CountedRenewals;

internal sealed record Loan(string Id, string BookId, DateOnly DueDate);

internal enum RenewalResult
{
    Renewed,
    Refused,
}
