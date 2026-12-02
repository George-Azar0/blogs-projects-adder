
using System.Net;
using System.Net.Http.Json;
using TheCreator.Tests.Infrastructure;
using Xunit;

namespace TheCreator.Tests.Endpoints;

public class AuthEndpointsTests
{
    private const string EditorEmail = "editor-test@example.com";
    private const string EditorPassword = "TestEditor123!";

    [Fact]
    public async Task Register_CreatesGastUser_AndUserCannotCreateBlog()
    {
        // Arrange
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = factory.CreateClient(
            new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
            {
                HandleCookies = true,
                AllowAutoRedirect = false
            });

        var email = $"test-{Guid.NewGuid()}@example.com";
        const string password = "NewUser123!";

        // Act: register
        var registerResponse = await client.PostAsJsonAsync(
            "/api/auth/register",
            new { email, password });

        // Assert: registration succeeded
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        // Act: log in with the newly registered account
        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { email, password });

        // Assert: login succeeded
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        // Act: try to create a blog as the newly registered user
        var blogResponse = await client.PostAsJsonAsync(
            "/api/blogs/",
            new
            {
                title = "Gast test blog",
                description = "This should not be created",
                date = "2026-11-30"
            });

        // Assert: Gast is not allowed to create content
        Assert.Equal(HttpStatusCode.Forbidden, blogResponse.StatusCode);
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsBadRequest()
    {
        // Arrange
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = factory.CreateClient();

        var email = $"duplicate-{Guid.NewGuid()}@example.com";
        const string password = "NewUser123!";

        var request = new { email, password };

        // Act
        await client.PostAsJsonAsync("/api/auth/register", request);
        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidEditorCredentials_ReturnsOk()
    {
        // Arrange
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = EditorEmail,
                password = EditorPassword
            });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = $"unknown-{Guid.NewGuid()}@example.com",
                password = "SomePassword123!"
            });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new TheCreatorWebApplicationFactory();
        using var client = factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = EditorEmail,
                password = "WrongPassword123!"
            });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
