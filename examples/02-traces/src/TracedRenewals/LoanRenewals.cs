using System.Diagnostics;

namespace TracedRenewals;

internal static class LoanRenewals
{
    public static void MapLoanRenewals(this IEndpointRouteBuilder app) =>
        app.MapPost("/loans/{loanId}/renewals", RenewLoan);

    private static async Task<IResult> RenewLoan(
        string loanId, LoanStore loans, CatalogueClient catalogue)
    {
        // .NET calls a span an Activity. This one is the request's, created by ASP.NET Core.
        Activity.Current?.SetTag("library.loan.id", loanId);

        if (loans.Find(loanId) is not { } loan)
        {
            return Results.NotFound();
        }

        return await catalogue.HasHoldAsync(loan.BookId)
            ? Results.Conflict("Another member is waiting for this book.")
            : Results.Ok(loans.Renew(loan));
    }
}
