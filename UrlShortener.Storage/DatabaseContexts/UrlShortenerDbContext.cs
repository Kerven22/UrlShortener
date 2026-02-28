using Microsoft.EntityFrameworkCore;
using UrlShortener.Storage.Configurations;
using UrlShortener.Storage.Entities;

namespace UrlShortener.Storage.DatabaseContexts;

public class UrlShortenerDbContext:DbContext
{
    public UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options) : base(options)
    {
    }

    public DbSet<ShortenedUrl> ShortenedUrls { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ShorteneredUrlConfiguration()); 
        base.OnModelCreating(modelBuilder);
    }
}