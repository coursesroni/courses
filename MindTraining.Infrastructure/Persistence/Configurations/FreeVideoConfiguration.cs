using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class FreeVideoConfiguration : IEntityTypeConfiguration<FreeVideo>
{
    public void Configure(EntityTypeBuilder<FreeVideo> builder)
    {
        builder.ToTable("FreeVideos");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.Property(x => x.TitleHe)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.BodyHe)
            .IsRequired();

        builder.Property(x => x.YoutubeId)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(x => x.EpisodeNumber)
            .IsRequired();

        builder.Property(x => x.CreatedOn)
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();

        builder.HasIndex(x => x.EpisodeNumber)
            .IsUnique();
    }
}

