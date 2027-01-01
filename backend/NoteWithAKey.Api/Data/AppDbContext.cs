using Microsoft.EntityFrameworkCore;
using NoteWithAKey.Api.Models;

namespace NoteWithAKey.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext>  options) : DbContext(options)
{
    public DbSet<Text> Texts => Set<Text>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Text>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.HasIndex(t => t.TextPasswordHash).IsUnique();
            entity.Property(t => t.TextPasswordHash).IsRequired().HasMaxLength(64);
            entity.Property(t => t.TextContent).HasMaxLength(5000).IsRequired();
            entity.Property(t => t.CreatedAt).IsRequired();
        });
    }
}