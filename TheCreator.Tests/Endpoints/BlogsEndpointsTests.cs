
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TheCreator.Tests.Infrastructure;
using Xunit;

namespace TheCreator.Tests.Endpoints;

public class BlogsEndpointsTests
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

    private static object CreateBlogRequest(string title = "Test blog")
    {
        return new
        {
            description = "A blog created by an integration test",
            title,
            date = "2026-11-30"
        };
    }

    // GET

    [Fact]
    public async Task GetAllBlogs_ReturnsOk()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();
        // Act
        var response = await client.GetAsync("/api/blogs");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAllBlogs_ReturnsBlogList()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        // Act
        var response = await client.GetAsync("/api/blogs");
        var blogs = await response.Content.ReadFromJsonAsync<JsonElement>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Array, blogs.ValueKind);
    }

    [Fact]
    public async Task GetBlogById_WhenBlogDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        // Act
        var response = await client.GetAsync("/api/blogs/-1");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // POST

    [Fact]
    public async Task CreateBlog_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/blogs", CreateBlogRequest());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateBlog_AsGuest_ReturnsForbidden()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/blogs", CreateBlogRequest());

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateBlog_AsEditor_CreatesBlogSuccessfully()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var newBlog = CreateBlogRequest("Created blog");

        // Act
        var response = await client.PostAsJsonAsync("/api/blogs", newBlog);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdBlog = await response.Content.ReadFromJsonAsync<JsonElement>();
        var blogId = createdBlog.GetProperty("id").GetInt32();

        var getResponse = await client.GetAsync($"/api/blogs/{blogId}");
        var savedBlog = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.Equal("Created blog", savedBlog.GetProperty("title").GetString());
        Assert.Equal(
            "A blog created by an integration test",
            savedBlog.GetProperty("description").GetString());
    }

    [Fact]
    public async Task CreateBlog_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var invalidBlog = new
        {
            description = "x",
            title = "x",
            date = "2026-11-30"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/blogs", invalidBlog);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // PUT

    [Fact]
    public async Task UpdateBlog_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        // Act
        var response = await client.PutAsJsonAsync(
            "/api/blogs/-1", CreateBlogRequest("Updated blog"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateBlog_AsGuest_ReturnsForbidden()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        // Act
        var response = await client.PutAsJsonAsync(
            "/api/blogs/-1", CreateBlogRequest("Updated blog"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateBlog_AsEditor_UpdatesBlogSuccessfully()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var createResponse = await client.PostAsJsonAsync(
            "/api/blogs", CreateBlogRequest("Original blog"));

        var createdBlog = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var blogId = createdBlog.GetProperty("id").GetInt32();

        var updatedBlog = new
        {
            description = "Updated description",
            title = "Updated blog",
            date = "2026-11-30"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/blogs/{blogId}", updatedBlog);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/blogs/{blogId}");
        var savedBlog = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal("Updated blog", savedBlog.GetProperty("title").GetString());
        Assert.Equal(
            "Updated description",
            savedBlog.GetProperty("description").GetString());
    }

    // DELETE

    [Fact]
    public async Task DeleteBlog_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await factory.CreateClientWithCsrfAsync();

        // Act
        var response = await client.DeleteAsync("/api/blogs/-1");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeleteBlog_AsGuest_ReturnsForbidden()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, GuestEmail, GuestPassword);

        // Act
        var response = await client.DeleteAsync("/api/blogs/-1");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteBlog_AsEditor_DeletesBlogSuccessfully()
    {
        // Arrange
        await using var factory = new TheCreatorWebApplicationFactory();
        using var client = await CreateAuthenticatedClient(
            factory, EditorEmail, EditorPassword);

        var createResponse = await client.PostAsJsonAsync(
            "/api/blogs", CreateBlogRequest());

        var createdBlog = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var blogId = createdBlog.GetProperty("id").GetInt32();

        // Act
        var response = await client.DeleteAsync($"/api/blogs/{blogId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync($"/api/blogs/{blogId}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
