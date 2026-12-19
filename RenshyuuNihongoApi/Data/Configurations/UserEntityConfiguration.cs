using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Guid AdminId = new("a7b8c9d0-0000-0000-0000-000000000100");

    // Mật khẩu gốc của user demo (chỉ dùng để login khi dev)
    public const string DemoPlainPassword = "Demo@123";

    // Hash của DemoPlainPassword, dán cứng để seed ổn định, không gọi HashPassword ở đây
    private const string AdminPasswordHash =
        "$2a$11$WCHb.33AJW2F/tNoR0Hcg.1kpYJVRuR1Gp8rXhhGBw9nOvk38Uqs6";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Username).IsUnique();
        builder.Property(x => x.Email).HasMaxLength(32);
        builder.Property(x => x.Username).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Password).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(32);
        builder.Property(x => x.CurrentLevel)
            .HasDefaultValue(Level.N5)
            .HasConversion<string>()
            .HasSentinel(Level.N5);

        builder.HasMany(u => u.Bookmarks);

        builder.HasData(new User
        {
            Id = AdminId,
            Email = "admin@renshyuu.local",
            CurrentLevel = Level.N5,
            Role = Role.Administrator,
            Username = "admin",
            Password = AdminPasswordHash,
            CreatedAt = SeedTimestamp,
            UpdatedAt = SeedTimestamp
        });
    }
}