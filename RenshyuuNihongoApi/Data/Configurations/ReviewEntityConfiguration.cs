using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Models;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.Data.Configurations;

public class ReviewEntityConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(x => x.Id);

        builder.ToTable(t => t.HasCheckConstraint(
            "ck_bookmarked_single_target",
            "num_nonnulls(vocabulary_id, grammar_id, kanji_id) = 1"));

        builder.HasIndex(x => new { x.UserId, x.VocabularyId }).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.GrammarId }).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.KanjiId }).IsUnique();
        
        builder.HasOne(b => b.User)
            .WithMany(u => u.Bookmarks)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Vocabulary)
            .WithMany(v => v.Bookmarks)
            .HasForeignKey(b => b.VocabularyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Grammar)
            .WithMany(g => g.Bookmarks)
            .HasForeignKey(b => b.GrammarId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Kanji)
            .WithMany(k => k.Bookmarks)
            .HasForeignKey(b => b.KanjiId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}