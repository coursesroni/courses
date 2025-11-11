using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class MediaResourceConfiguration : IEntityTypeConfiguration<MediaResource>
{
    public void Configure(EntityTypeBuilder<MediaResource> builder)
    {
        builder.ToTable("MediaResources");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Url)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Caption)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedOn)
            .IsRequired();
    }
}

