
using Microsoft.EntityFrameworkCore;
using TheCreator.Api.Models;

namespace TheCreator.Api.Data;
// Represents the database context for TheCreator application, providing access to the database and managing entities.
// The TheCreatorContext class inherits from DbContext and defines DbSet properties for the Blog, Project, and LangType entities.
public class TheCreatorContext(
    DbContextOptions<TheCreatorContext> options)
    : DbContext(options)
{// The blogs in the portfolio, e.g., a blog post about a project or a tutorial.
    public DbSet<Blog> Blogs => Set<Blog>();
// The projects in the portfolio, e.g., a website, a game, a library, etc.
    public DbSet<Project> Projects => Set<Project>();
// The language types for projects, e.g., C#, JavaScript, Python, etc.
    public DbSet<LangType> LangTypes => Set<LangType>();
}
