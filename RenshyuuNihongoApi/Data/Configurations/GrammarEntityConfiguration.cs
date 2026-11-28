using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class GrammarEntityConfiguration : IEntityTypeConfiguration<Grammar>
{
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Guid DesuGrammarId =
        new("a1b2c3d4-0000-0000-0000-000000000100");

    public void Configure(EntityTypeBuilder<Grammar> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Pattern)
            .IsRequired()
            .HasMaxLength(255)
            .HasDefaultValue("");

        builder.Property(x => x.Structure)
            .IsRequired()
            .HasMaxLength(255)
            .HasDefaultValue("");

        builder.Property(x => x.Meaning)
            .IsRequired()
            .HasMaxLength(255)
            .HasDefaultValue("");

        builder.Property(x => x.Explanation)
            .HasMaxLength(1000);

        builder.Property(x => x.Level)
            .HasConversion<string>()
            .HasDefaultValue(Level.N5)
            .HasSentinel(Level.N5);

        builder.HasOne(x => x.Lesson)
            .WithMany(x => x.Grammars)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Notes)
            .WithOne(x => x.Grammar)
            .HasForeignKey(x => x.GrammarId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(x => x.Examples)
            .WithOne(x => x.Grammar)
            .HasForeignKey(x => x.GrammarId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(x => x.Pattern);
        builder.HasIndex(x => x.Level);

        builder.HasData(GetSeedData());
    }

    private static Guid SeedId(int n) =>
        new($"a1b2c3d4-0000-0000-0000-{n:D12}");
    
    public static Guid GrammarIdBySeedNumber(int n)
    {
        return n switch
        {
            >= 1 and <= 15 => SeedId(n),
            _ => throw new ArgumentOutOfRangeException(nameof(n))
        };
    }

    private static Grammar Create(
        Guid id,
        int bai,
        string pattern,
        string structure,
        string meaning,
        string explanation) => new()
    {
        Id = id,
        Pattern = pattern,
        Structure = structure,
        Meaning = meaning,
        Explanation = explanation,
        Level = Level.N5,
        LessonId = LessonEntityConfiguration.MinnaLessonId(bai),
        CreatedAt = SeedTimestamp,
        UpdatedAt = SeedTimestamp
    };

    private static Grammar Create(
        int n,
        int bai,
        string pattern,
        string structure,
        string meaning,
        string explanation) =>
        Create(SeedId(n), bai, pattern, structure, meaning, explanation);

    private static Grammar[] GetSeedData() =>
    [
        // Record gốc - bài 1
        Create(
            DesuGrammarId, 1,
            "〜です",
            "N は N です",
            "Là...",
            "Dùng để giới thiệu hoặc mô tả danh tính, trạng thái."
        ),

        // ===== Bài 1 =====
        Create(
            1, 1,
            "〜じゃありません",
            "N は N じゃありません",
            "Không phải là...",
            "Dạng phủ định của です, dùng để phủ định danh từ."
        ),

        Create(
            2, 1,
            "〜ですか",
            "S + ですか",
            "...phải không?",
            "Thêm か vào cuối câu để tạo câu hỏi Yes/No."
        ),

        Create(
            3, 1,
            "〜も",
            "N も N です",
            "Cũng là...",
            "Trợ từ も thay thế は hoặc が để chỉ sự giống nhau, 'cũng'."
        ),

        Create(
            4, 1,
            "〜の",
            "N1 の N2",
            "N2 của N1",
            "Trợ từ の nối hai danh từ, thể hiện sở hữu, thuộc tính hoặc nguồn gốc."
        ),

        // ===== Bài 2 =====
        Create(
            5, 2,
            "これ/それ/あれ",
            "これ/それ/あれ は N です",
            "Cái này / cái đó / cái kia là...",
            "Chỉ định đồ vật theo khoảng cách: gần người nói, gần người nghe, xa cả hai."
        ),

        // ===== Bài 5 =====
        Create(
            7, 5,
            "〜に行きます",
            "Địa điểm に 行きます",
            "Đi đến...",
            "Trợ từ に chỉ điểm đến của các động từ di chuyển (行きます、来ます、帰ります)."
        ),

        Create(
            9, 5,
            "〜と一緒に",
            "N と 一緒に V ます",
            "Cùng với N làm gì",
            "Diễn tả hành động thực hiện cùng người khác."
        ),

        // ===== Bài 6 =====
        Create(
            6, 6,
            "〜を〜ます",
            "N を V ます",
            "Làm (hành động) với N",
            "Trợ từ を đánh dấu tân ngữ trực tiếp của động từ."
        ),

        Create(
            8, 6,
            "〜で〜ます",
            "Địa điểm で V ます",
            "Làm gì ở đâu",
            "Trợ từ で chỉ nơi diễn ra hành động."
        ),

        Create(
            14, 6,
            "〜ませんか",
            "V ませんか",
            "Bạn có... không? (rủ rê)",
            "Dùng để mời, rủ ai đó làm gì một cách lịch sự."
        ),

        Create(
            15, 6,
            "〜ましょう",
            "V ましょう",
            "Cùng... nào",
            "Dùng để đề nghị hoặc chủ động rủ cùng làm việc gì."
        ),

        // ===== Bài 13 =====
        Create(
            10, 13,
            "〜がほしいです",
            "N が ほしいです",
            "Muốn có N",
            "Diễn tả mong muốn sở hữu một vật."
        ),

        Create(
            11, 13,
            "〜たいです",
            "V(ます bỏ ます) たいです",
            "Muốn làm gì",
            "Diễn tả mong muốn thực hiện một hành động."
        ),

        // ===== Bài 14 =====
        Create(
            12, 14,
            "〜ています",
            "V て います",
            "Đang làm...",
            "Diễn tả hành động đang diễn ra hoặc trạng thái kéo dài."
        ),

        Create(
            13, 14,
            "〜てください",
            "V て ください",
            "Hãy làm... / Xin hãy...",
            "Dùng để nhờ vả, yêu cầu hoặc chỉ dẫn lịch sự."
        )
    ];
}