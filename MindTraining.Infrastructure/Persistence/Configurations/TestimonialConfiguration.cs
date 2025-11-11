using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.ToTable("Testimonials");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.RoleHe)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.QuoteHe)
            .IsRequired();

        builder.Property(x => x.AvatarUrl)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.CreatedOn)
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();

        builder.HasOne(x => x.Course)
            .WithMany()
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Cohort)
            .WithMany()
            .HasForeignKey(x => x.CohortId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

