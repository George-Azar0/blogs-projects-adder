using TheCreator.Api.Data;
using Microsoft.AspNetCore.Identity;
using TheCreator.Api.Models;
using TheCreator.Api.Endpoints;
using TheCreator.Api.Services;
// The Program.cs file is the entry point of the application.
//  It sets up the web application, configures services, and maps the API endpoints for blogs, projects, and language types.
var builder = WebApplication.CreateBuilder(args);

builder.AddTheCreatorDb();

// Configure Identity
builder.Services
    .AddIdentity<User, IdentityRole>() //registers Identity services
    .AddEntityFrameworkStores<TheCreatorContext>() // tells Identity to use TheCreatorContext for storing user and role information
    .AddDefaultTokenProviders(); // adds token providers for generating tokens for password reset, email confirmation, etc.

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
});

// Configure authorization
builder.Services.AddAuthorization(options =>
{ // Add a policy that requires the user to have either the "Editor" or "Admin" role to edit content.
    options.AddPolicy("CanEditContent", policy =>
        policy.RequireRole("Editor", "Admin"));
});

builder.Services.AddValidation();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogService, BlogService>();
builder.Services.AddScoped<ILangTypeService, LangTypeService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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