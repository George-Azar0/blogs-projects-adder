using TheCreator.Api.Data;
using Microsoft.AspNetCore.Identity;
using TheCreator.Api.Models;
using TheCreator.Api.Endpoints;
using TheCreator.Api.Services;
using Microsoft.AspNetCore.HttpOverrides;
// The Program.cs file is the entry point of the application.
//  It sets up the web application, configures services, and maps the API endpoints for blogs, projects, and language types.
var builder = WebApplication.CreateBuilder(args);

builder.AddTheCreatorDb();

// Configure Identity
builder.Services
    .AddIdentity<User, IdentityRole>() //registers Identity services
    .AddEntityFrameworkStores<TheCreatorContext>() // tells Identity to use TheCreatorContext for storing user and role information
    .AddDefaultTokenProviders(); // adds token providers for generating tokens for password reset, email confirmation, etc.

// Configure CSRF protection.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";

    options.Cookie.Name = "TheCreator.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    // zet de secure policy van de cookie als development, anders always. Dit zorgt ervoor dat de cookie alleen via HTTPS wordt verzonden in productieomgevingen.
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
});
// Configure cookie authentication for API responses.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Configure authorization
builder.Services.AddAuthorization(options =>
{ // Add a policy that requires the user to have either the "Editor" or "Admin" role to edit content.
    options.AddPolicy("CanEditContent", policy =>
        policy.RequireRole("Editor", "Admin"));
});

// Configure forwarded headers to handle reverse proxy scenarios.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddValidation();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogService, BlogService>();
builder.Services.AddScoped<ILangTypeService, LangTypeService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseForwardedHeaders();

// Configure authentication and authorization
app.UseAuthentication(); // identifies authentication cookies.
app.UseAuthorization(); // checks permissions.

// Map API endpoints
app.MapBlogsEndpoints();
app.MapProjectsEndpoints();
app.MapLangTypesEndpoints();
app.MapAuthEndpoints();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MigrateDb();
await IdentitySeeder.SeedAsync(app);

app.Run();

public partial class Program { }