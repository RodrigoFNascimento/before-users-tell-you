namespace LoggedRenewals;

internal static class CatalogueSetup
{
    public static void AddCatalogue(this WebApplicationBuilder builder)
    {
        var catalogue = builder.Configuration.GetRequiredSection("Catalogue");

        builder.Services.AddHttpClient<CatalogueClient>(http =>
        {
            http.BaseAddress = catalogue.GetValue<Uri>("Address");
            http.Timeout = catalogue.GetValue<TimeSpan>("Timeout");
        });
    }
}
