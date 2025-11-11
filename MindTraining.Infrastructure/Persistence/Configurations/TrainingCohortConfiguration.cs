using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MindTraining.Domain.Entities;

namespace MindTraining.Infrastructure.Persistence.Configurations;

public class TrainingCohortConfiguration : IEntityTypeConfiguration<TrainingCohort>
{
    public void Configure(EntityTypeBuilder<TrainingCohort> builder)
    {
        builder.ToTable("TrainingCohorts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.Property(x => x.TitleHe)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.DescriptionHe)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .HasColumnType("date");

        builder.Property(x => x.EndDate)
            .HasColumnType("date");

        builder.Property(x => x.MeetingDayOfWeek)
            .IsRequired();

        builder.Property(x => x.MeetingStartTimeUtc)
            .HasColumnType("time");

        builder.Property(x => x.MeetingEndTimeUtc)
            .HasColumnType("time");

        builder.Property(x => x.PriceTierFull)
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.PriceTierHalf)
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.PriceTierRecordings)
            .HasColumnType("decimal(10,2)");

        builder.Property(x => x.SignupFormUrl)
            .HasMaxLength(512);

        builder.Property(x => x.DiscordInviteUrl)
            .HasMaxLength(512);

        builder.Property(x => x.BonusPdfUrl)
            .HasMaxLength(512);

        builder.Property(x => x.CreatedOn)
            .HasDefaultValueSql("GETUTCDATE()")
            .ValueGeneratedOnAdd();
    }
}

