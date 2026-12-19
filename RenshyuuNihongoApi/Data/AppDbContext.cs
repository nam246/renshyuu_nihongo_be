using Microsoft.EntityFrameworkCore;
using RenshyuuNihongoApi.Models;
using RenshyuuNihongoApi.Models.MockTest;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
 
    public DbSet<User> Users { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<Vocabulary> Vocabularies { get; set; }
    public DbSet<Grammar> Grammars { get; set; }
    public DbSet<Kanji> Kanjis { get; set; }
    public DbSet<MockTest> MockTests { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Listening> Listenings { get; set; }
    public DbSet<Reading> Readings { get; set; }
    public DbSet<Media> Medias { get; set; }
    public DbSet<Example> Examples { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
 
        base.OnModelCreating(modelBuilder);
    }
}