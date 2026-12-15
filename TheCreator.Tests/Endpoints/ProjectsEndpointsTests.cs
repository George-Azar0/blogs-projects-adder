
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TheCreator.Tests.Infrastructure;
using Xunit;

namespace TheCreator.Tests.Endpoints;

public class ProjectsEndpointsTests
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
            new { name = "Test language" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return json.RootElement.GetProperty("id").GetInt32();
    }

    private static object CreateProjectRequest(
        int langTypeId,
        string title = "Test project")
    {
        return new
        {
            description = "A project created by an integration test",
            title,
            langTypeID = langTypeId,
            image = "test-image.png",
            gitHubUrl = "https://github.com/example/test-project",
            date = "2026-11-30"
        };
    }

    private static async Task<int> CreateProjectAsync(
        HttpClient client,
        int langTypeId)
    {
        var response = await client.PostAsJsonAsync(
            "/api/projects/",
            CreateProjectRequest(langTypeId));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return json.RootElement.GetProperty("id").GetInt32();
    }

    // GET

    [Fact]
    public async Task GetAllProjects_ReturnsOk()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.GetAsync("/api/projects/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProject_WhenProjectDoesNotExist_ReturnsNotFound()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.GetAsync("/api/projects/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // POST

    [Fact]
    public async Task CreateProject_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.PostAsJsonAsync(
            "/api/projects/",
            CreateProjectRequest(1));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateProject_AsGuest_ReturnsForbidden()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        var response = await client.PostAsJsonAsync(
            "/api/projects/",
            CreateProjectRequest(1));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateProject_AsEditor_CreatesProjectSuccessfully()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var langTypeId = await CreateLangTypeAsync(client);

        var response = await client.PostAsJsonAsync(
            "/api/projects/",
            CreateProjectRequest(langTypeId, "Created project"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var projectId = json.RootElement.GetProperty("id").GetInt32();

        var getResponse = await client.GetAsync($"/api/projects/{projectId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var project = JsonDocument.Parse(
            await getResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            "Created project",
            project.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task CreateProject_WithInvalidLangType_ReturnsBadRequest()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var response = await client.PostAsJsonAsync(
            "/api/projects/",
            CreateProjectRequest(999999));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // PUT

    [Fact]
    public async Task UpdateProject_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.PutAsJsonAsync(
            "/api/projects/1",
            CreateProjectRequest(1, "Updated project"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProject_AsGuest_ReturnsForbidden()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        var response = await client.PutAsJsonAsync(
            "/api/projects/1",
            CreateProjectRequest(1, "Updated project"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProject_AsEditor_UpdatesProjectSuccessfully()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var langTypeId = await CreateLangTypeAsync(client);
        var projectId = await CreateProjectAsync(client, langTypeId);

        var response = await client.PutAsJsonAsync(
            $"/api/projects/{projectId}",
            CreateProjectRequest(langTypeId, "Updated project"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/projects/{projectId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        using var json = JsonDocument.Parse(
            await getResponse.Content.ReadAsStringAsync());

        Assert.Equal(
            "Updated project",
            json.RootElement.GetProperty("title").GetString());
    }

    // DELETE

    [Fact]
    public async Task DeleteProject_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        var response = await client.DeleteAsync("/api/projects/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProject_AsGuest_ReturnsForbidden()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);
        var response = await client.DeleteAsync("/api/projects/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProject_AsEditor_DeletesProjectSuccessfully()
    {
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var langTypeId = await CreateLangTypeAsync(client);
        var projectId = await CreateProjectAsync(client, langTypeId);

        var deleteResponse = await client.DeleteAsync(
            $"/api/projects/{projectId}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/projects/{projectId}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
