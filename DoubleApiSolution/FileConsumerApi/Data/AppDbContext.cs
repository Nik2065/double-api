using FileConsumerApi;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<CommandDb> Commands => Set<CommandDb>();

    public DbSet<ConsumerFileDb> ConsumerFiles => Set<ConsumerFileDb>();
}