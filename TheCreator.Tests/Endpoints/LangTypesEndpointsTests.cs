
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TheCreator.Tests.Infrastructure;
using Xunit;

namespace TheCreator.Tests.Endpoints;

public class LangTypesEndpointsTests
{
    private const string EditorEmail = "editor-test@example.com";
    private const string EditorPassword = "TestEditor123!";
    private const string GuestEmail = "gast-test@example.com";
    private const string GuestPassword = "TestGast123!";

    private async Task<HttpClient> CreateAuthenticatedClient(
    TheCreatorWebApplicationFactory factory,
    string email,
    string password)
    {
        var client = await factory.CreateClientWithCsrfAsync();

        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email, password });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        // Na het inloggen is een nieuwe CSRF-token nodig.
        await CsrfTestExtensions.RefreshCsrfTokenAsync(client);

        return client;
    }

    private static async Task<int> CreateLangTypeAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/langtypes/",
            new { name = $"Test language {Guid.NewGuid()}" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return json.RootElement.GetProperty("id").GetInt32();
    }

    private static object CreateProjectRequest(int langTypeId)
    {
        return new
        {
            description = "A project created for a language type test",
            title = "Test project",
            langTypeID = langTypeId,
            image = "test-image.png",
            gitHubUrl = "https://github.com/example/test-project",
            date = "2026-11-30"
        };
    }

    // GET

    [Fact]
    public async Task GetAllLangTypes_ReturnsOk()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.GetAsync("/api/langtypes/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetLangType_WhenItDoesNotExist_ReturnsNotFound()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.GetAsync("/api/langtypes/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // POST

    [Fact]
    public async Task CreateLangType_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.PostAsJsonAsync(
            "/api/langtypes/",
            new { name = "Test language" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateLangType_AsGuest_ReturnsForbidden()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        var response = await client.PostAsJsonAsync(
            "/api/langtypes/",
            new { name = "Test language" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateLangType_AsEditor_CreatesLangTypeSuccessfully()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var name = $"Created {Guid.NewGuid()}";

        var response = await client.PostAsJsonAsync(
            "/api/langtypes/",
            new { name });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var langTypeId = json.RootElement.GetProperty("id").GetInt32();

        var getResponse = await client.GetAsync(
            $"/api/langtypes/{langTypeId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var langType = JsonDocument.Parse(
            await getResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            name,
            langType.RootElement.GetProperty("name").GetString());
    }

    // PUT

    [Fact]
    public async Task UpdateLangType_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.PutAsJsonAsync(
            "/api/langtypes/1",
            new { name = "Updated language" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateLangType_AsGuest_ReturnsForbidden()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        var response = await client.PutAsJsonAsync(
            "/api/langtypes/1",
            new { name = "Updated language" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateLangType_AsEditor_UpdatesLangTypeSuccessfully()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var langTypeId = await CreateLangTypeAsync(client);
        var updatedName = $"Updated {Guid.NewGuid()}";
        var response = await client.PutAsJsonAsync(
            $"/api/langtypes/{langTypeId}",
            new { name = updatedName });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/langtypes/{langTypeId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var json = JsonDocument.Parse(
            await getResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            updatedName,
            json.RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public async Task UpdateLangType_WhenItDoesNotExist_ReturnsNotFound()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var response = await client.PutAsJsonAsync(
            "/api/langtypes/999999",
            new { name = "Updated language" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // DELETE

    [Fact]
    public async Task DeleteLangType_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.DeleteAsync("/api/langtypes/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeleteLangType_AsGuest_ReturnsForbidden()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        var response = await client.DeleteAsync("/api/langtypes/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteLangType_AsEditor_DeletesLangTypeSuccessfully()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var langTypeId = await CreateLangTypeAsync(client);

        var response = await client.DeleteAsync(
            $"/api/langtypes/{langTypeId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/langtypes/{langTypeId}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteLangType_WhenUsedByProject_ReturnsConflict()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var langTypeId = await CreateLangTypeAsync(client);

        // Create a project that uses this language type.
        var projectResponse = await client.PostAsJsonAsync(
            "/api/projects/",
            CreateProjectRequest(langTypeId));

        Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);

        // Attempt to delete the language type that the project uses.
        var deleteResponse = await client.DeleteAsync(
            $"/api/langtypes/{langTypeId}");

        Assert.Equal(HttpStatusCode.Conflict, deleteResponse.StatusCode);
    }
}
