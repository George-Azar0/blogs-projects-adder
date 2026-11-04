using TheCreator.Api.Data;
using TheCreator.Api.Endpoints;
using TheCreator.Api.Services;
// The Program.cs file is the entry point of the application.
//  It sets up the web application, configures services, and maps the API endpoints for blogs, projects, and language types.
var builder = WebApplication.CreateBuilder(args);

builder.AddTheCreatorDb();
builder.Services.AddValidation();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogService, BlogService>();
builder.Services.AddScoped<ILangTypeService, LangTypeService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Map API endpoints
app.MapBlogsEndpoints();
app.MapProjectsEndpoints();
app.MapLangTypesEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MigrateDb();

app.Run();