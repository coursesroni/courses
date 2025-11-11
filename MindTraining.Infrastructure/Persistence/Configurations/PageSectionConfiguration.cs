using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class PageSectionConfiguration : IEntityTypeConfiguration<PageSection>
{
    public void Configure(EntityTypeBuilder<PageSection> builder)
    {
        builder.ToTable("PageSections");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PageKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.SectionKey)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.Property(x => x.TitleHe)
            .HasMaxLength(256);

        builder.Property(x => x.SubtitleHe)
            .HasMaxLength(512);

        builder.Property(x => x.MediaUrl)
            .HasMaxLength(512);

        builder.Property(x => x.VideoUrl)
            .HasMaxLength(512);

        builder.Property(x => x.ButtonTextHe)
            .HasMaxLength(128);

        builder.Property(x => x.ButtonLink)
            .HasMaxLength(512);

        builder.Property(x => x.JsonPayload);

        builder.Property(x => x.CreatedOn)
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();
    }
}

