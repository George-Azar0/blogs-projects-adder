using System.Net;
using System.Net.Http.Json;

namespace TheCreator.Tests.Infrastructure;

public static class CsrfTestExtensions
{
    public static async Task<HttpClient> CreateClientWithCsrfAsync(
        this TheCreatorWebApplicationFactory factory)
    {
        var client = factory.CreateClient(
            new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
            {
                HandleCookies = true,
                AllowAutoRedirect = false
            });

        await RefreshCsrfTokenAsync(client);

        return client;
    }

    public static async Task RefreshCsrfTokenAsync(HttpClient client)
    {
        // Verwijder eventueel een oude token.
        client.DefaultRequestHeaders.Remove("X-CSRF-TOKEN");

        // Haal een token op voor de huidige identiteit.
        var response = await client.GetAsync("/api/auth/csrf");

        if (response.StatusCode != HttpStatusCode.OK)
        {
            throw new InvalidOperationException(
                "Het ophalen van het CSRF-token is mislukt.");
        }

        var result = await response.Content
            .ReadFromJsonAsync<CsrfTokenResponse>();

        if (string.IsNullOrWhiteSpace(result?.Token))
        {
            throw new InvalidOperationException(
                "De API heeft geen geldig CSRF-token teruggegeven.");
        }

        client.DefaultRequestHeaders.Add("X-CSRF-TOKEN", result.Token);
    }

    private sealed class CsrfTokenResponse
    {
        public string? Token { get; set; }
    }
}