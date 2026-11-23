using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class MockTestEntityConfiguration : IEntityTypeConfiguration<MockTest>
{
    // Timestamp cố định. KHÔNG dùng DateTime.UtcNow.
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // ID của MockTest gốc, public để các config khác (ví dụ Question) tham chiếu
    public static readonly Guid MockTestN5Id = new("e5f6a7b8-0000-0000-0000-000000000100");

    public void Configure(EntityTypeBuilder<MockTest> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasMany(x => x.Questions)
            .WithOne(x => x.MockTest)
            .HasForeignKey(x => x.MockTestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(new MockTest
        {
            Id = MockTestN5Id,
            Level = Level.N5,
            CreatedAt = SeedTimestamp,
            UpdatedAt = SeedTimestamp
        });
    }
}