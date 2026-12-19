using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.Data.Configurations;

public class MediaEntityConfiguration : IEntityTypeConfiguration<Media>
{
    public void Configure(EntityTypeBuilder<Media> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Url).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Path).HasMaxLength(200).IsRequired();
        builder.Property(x => x.MimeType).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Size).IsRequired();
    }
}