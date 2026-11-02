
using Microsoft.EntityFrameworkCore;
using TheCreator.Api.Models;

namespace TheCreator.Api.Data;

public class TheCreatorContext(
    DbContextOptions<TheCreatorContext> options)
    : DbContext(options)
{
    public DbSet<Blog> Blogs => Set<Blog>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<LangType> LangTypes => Set<LangType>();
}
