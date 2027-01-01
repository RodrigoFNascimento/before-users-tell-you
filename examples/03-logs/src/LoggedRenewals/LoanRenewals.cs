using System.Diagnostics;

namespace LoggedRenewals;

internal static class LoanRenewals
{
    public static void MapLoanRenewals(this IEndpointRouteBuilder app) =>
        app.MapPost("/loans/{loanId}/renewals", RenewLoan);

    private static async Task<IResult> RenewLoan(
        string loanId, LoanStore loans, CatalogueClient catalogue, RenewalCounter counter)
    {
        Activity.Current?.SetTag("library.loan.id", loanId);

        if (loans.Find(loanId) is not { } loan)
        {
            return Results.NotFound();
        }

        if (await catalogue.HasHoldAsync(loan.BookId))
        {
            counter.Count(RenewalResult.Refused);
            return Results.Conflict("Another member is waiting for this book.");
        }

        counter.Count(RenewalResult.Renewed);
        return Results.Ok(loans.Renew(loan));
    }
}
