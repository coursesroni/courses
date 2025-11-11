using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class CourseObjectiveConfiguration : IEntityTypeConfiguration<CourseObjective>
{
    public void Configure(EntityTypeBuilder<CourseObjective> builder)
    {
        builder.ToTable("CourseObjectives");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TextHe)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.OrderIndex)
            .IsRequired();

        builder.Property(x => x.CreatedOn)
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();
    }
}

