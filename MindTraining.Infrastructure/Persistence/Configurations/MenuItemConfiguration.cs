using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.ToTable("MenuItems");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => new { x.Location, x.OrderIndex })
            .IsUnique();

        builder.Property(x => x.TitleHe)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.Href)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.Location)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(x => x.CreatedOn)
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();
    }
}

