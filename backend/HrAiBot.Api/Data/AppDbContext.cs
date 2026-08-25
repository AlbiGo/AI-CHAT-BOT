using HrAiBot.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HrAiBot.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();
    public DbSet<ChatLog> ChatLogs => Set<ChatLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FileName).HasMaxLength(512).IsRequired();
            entity.Property(x => x.ContentType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.StoragePath).HasMaxLength(1024);
            entity.HasMany(x => x.Chunks)
                .WithOne(x => x.Document!)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Text).IsRequired();
            entity.Property(x => x.EmbeddingJson).IsRequired();
            entity.HasIndex(x => x.DocumentId);
        });

        modelBuilder.Entity<ChatLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Question).IsRequired();
            entity.Property(x => x.Answer).IsRequired();
        });
    }
}
