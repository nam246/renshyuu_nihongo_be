using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class QuestionEntityConfiguration : IEntityTypeConfiguration<Question>
{
    // Timestamp cố định. KHÔNG dùng DateTime.UtcNow.
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // ID của Question gốc, public để các config khác tham chiếu
    public static readonly Guid QuestionWatashiId = new("f6a7b8c9-0000-0000-0000-000000000100");

    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Section).IsRequired();
        builder.Property(x => x.Answers)
            .IsRequired()
            .Metadata.SetValueComparer(new ValueComparer<List<string>>(
                (left, right) => left == null
                    ? right == null
                    : right != null && left.SequenceEqual(right),
                value => value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
                value => value.ToList()));

        builder.HasData(new
        {
            Id = QuestionWatashiId,
            Section = Section.Vocabulary,
            Text = "「私」の読み方は何ですか。",
            Answers = new List<string> { "わたし", "あなた", "たべる", "にち" },
            CorrectAnswer = "わたし",
            MockTestId = (Guid?)MockTestEntityConfiguration.MockTestN5Id,
            CreatedAt = SeedTimestamp,
            UpdatedAt = SeedTimestamp
        });
    }
}