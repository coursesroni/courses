using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.Property(x => x.TitleHe)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.ShortHe)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.BodyHe)
            .IsRequired();

        builder.Property(x => x.DurationHours)
            .IsRequired();

        builder.Property(x => x.IsCEU)
            .IsRequired();

        builder.Property(x => x.CEUHours);

        builder.Property(x => x.Price)
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.ThumbnailUrl)
            .HasMaxLength(512);

        builder.Property(x => x.VideoTrailerUrl)
            .HasMaxLength(512);

        builder.Property(x => x.CreatedOn)
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();

        builder.HasMany(x => x.LearningObjectives)
            .WithOne(o => o.Course)
            .HasForeignKey(o => o.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

