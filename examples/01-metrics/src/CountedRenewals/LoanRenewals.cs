namespace CountedRenewals;

internal static class LoanRenewals
{
    public static void MapLoanRenewals(this IEndpointRouteBuilder app) =>
        app.MapPost("/loans/{loanId}/renewals", RenewLoan);

    private static IResult RenewLoan(
        string loanId, LoanStore loans, RenewalCounter counter)
    {
        if (loans.Find(loanId) is not { } loan)
        {
            return Results.NotFound();
        }

        // A book someone else is waiting for can't be renewed.
        if (loans.HasHold(loan.BookId))
        {
            counter.Count(RenewalResult.Refused);
            return Results.Conflict("Another member is waiting for this book.");
        }

        counter.Count(RenewalResult.Renewed);
        return Results.Ok(loans.Renew(loan));
    }
}
