using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Guid DemoUserId = new("a7b8c9d0-0000-0000-0000-000000000100");

    // Mật khẩu gốc của user demo (chỉ dùng để login khi dev)
    public const string DemoPlainPassword = "Demo@123";

    // Hash của DemoPlainPassword, dán cứng để seed ổn định, không gọi HashPassword ở đây
    private const string DemoPasswordHash =
        "$2a$11$WCHb.33AJW2F/tNoR0Hcg.1kpYJVRuR1Gp8rXhhGBw9nOvk38Uqs6";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Email).IsUnique();

        builder.Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.HasData(new User
        {
            Id = DemoUserId,
            Email = "demo@renshyuu.local",
            Name = "Demo User",
            Role = Role.Administrator,
            Username = "demo",
            Password = DemoPasswordHash,
            CreatedAt = SeedTimestamp,
            UpdatedAt = SeedTimestamp
        });
    }
}