using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Models;
using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.Data.Configurations;

public class LessonEntityConfiguration : IEntityTypeConfiguration<Lesson>
{
    // Timestamp cố định. KHÔNG dùng DateTime.UtcNow.
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // ID của Lesson bài 1 (record gốc), public để các config khác tham chiếu
    public static readonly Guid Lesson1Id = new("b2c3d4e5-0000-0000-0000-000000000100");

    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasDefaultValueSql("gen_random_uuid()");
        builder.Property(x => x.LessonNumber)
            .IsRequired();
        builder.Property(x => x.Source);
        builder.Property(x => x.Level)
            .HasConversion<string>()
            .IsRequired();
        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(x => x.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAddOrUpdate();

        builder.HasIndex(x => x.LessonNumber).IsUnique();
        builder.HasIndex(x => x.Level);
        builder.HasIndex(x => x.Source);

        builder.HasMany(x => x.Vocabularies)
            .WithOne(v => v.Lesson)
            .HasForeignKey(v => v.LessonId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Grammars)
            .WithOne(g => g.Lesson)
            .HasForeignKey(g => g.LessonId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Kanjis)
            .WithOne(k => k.Lesson)
            .HasForeignKey(k => k.LessonId)
            .OnDelete(DeleteBehavior.SetNull);

        // Seed data
        builder.HasData(GetSeedData());
    }

    private static Guid SeedId(int n) =>
        new($"b2c3d4e5-0000-0000-0000-{n:D12}");

    // Dùng cho seed Grammar/Vocabulary/Kanji tham chiếu tới Lesson theo số bài Minna
    public static Guid MinnaLessonId(int bai) => LessonIdByNumber(bai);

    public static Guid LessonIdByNumber(int lessonNumber) => lessonNumber switch
    {
        1 => Lesson1Id,
        2 => SeedId(1),
        3 => SeedId(2),
        4 => SeedId(3),
        5 => SeedId(4),
        6 => SeedId(5),
        13 => SeedId(20),
        14 => SeedId(21),
        26 => SeedId(6),
        27 => SeedId(7),
        28 => SeedId(8),
        29 => SeedId(9),
        30 => SeedId(10),
        51 => SeedId(11),
        52 => SeedId(12),
        53 => SeedId(13),
        54 => SeedId(14),
        71 => SeedId(15),
        72 => SeedId(16),
        73 => SeedId(17),
        91 => SeedId(18),
        92 => SeedId(19),
        _ => throw new ArgumentOutOfRangeException(nameof(lessonNumber), $"Chưa seed Lesson số {lessonNumber}")
    };

    private static Lesson Create(Guid id, int lessonNumber, string source, Level level) => new()
    {
        Id = id,
        LessonNumber = lessonNumber,
        Source = source,
        Level = level,
        CreatedAt = SeedTimestamp,
        UpdatedAt = SeedTimestamp
    };

    private static Lesson Create(int seq, int lessonNumber, string source, Level level) =>
        Create(SeedId(seq), lessonNumber, source, level);

    private static Lesson[] GetSeedData()
    {
        const string minna = "Minna no Nihongo";
        const string tryN3 = "Try! N3";
        const string shinN2 = "Shin Kanzen Master N2";
        const string shinN1 = "Shin Kanzen Master N1";

        return
        [
            // Record gốc (N5 - bài 1)
            Create(Lesson1Id, 1, minna, Level.N5),

            // N5 - Minna no Nihongo bài 2-6
            Create(1, 2, minna, Level.N5),
            Create(2, 3, minna, Level.N5),
            Create(3, 4, minna, Level.N5),
            Create(4, 5, minna, Level.N5),
            Create(5, 6, minna, Level.N5),

            // N5 - Minna no Nihongo bài 13-14 (BỔ SUNG, file cũ thiếu)
            Create(20, 13, minna, Level.N5),
            Create(21, 14, minna, Level.N5),

            // N4 - Minna no Nihongo bài 26-30
            Create(6, 26, minna, Level.N4),
            Create(7, 27, minna, Level.N4),
            Create(8, 28, minna, Level.N4),
            Create(9, 29, minna, Level.N4),
            Create(10, 30, minna, Level.N4),

            // N3
            Create(11, 51, tryN3, Level.N3),
            Create(12, 52, tryN3, Level.N3),
            Create(13, 53, tryN3, Level.N3),
            Create(14, 54, tryN3, Level.N3),

            // N2
            Create(15, 71, shinN2, Level.N2),
            Create(16, 72, shinN2, Level.N2),
            Create(17, 73, shinN2, Level.N2),

            // N1
            Create(18, 91, shinN1, Level.N1),
            Create(19, 92, shinN1, Level.N1),
        ];
    }
}