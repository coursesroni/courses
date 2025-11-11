using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MindTraining.Domain.Entities;
using MindTraining.Infrastructure.Identity;

namespace MindTraining.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TrainingProgram> TrainingPrograms => Set<TrainingProgram>();

    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();

    public DbSet<MediaResource> MediaResources => Set<MediaResource>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<CourseObjective> CourseObjectives => Set<CourseObjective>();

    public DbSet<FreeVideo> FreeVideos => Set<FreeVideo>();

    public DbSet<TrainingCohort> TrainingCohorts => Set<TrainingCohort>();

    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    public DbSet<PageSection> PageSections => Set<PageSection>();

    public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();

    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        SeedData.Seed(builder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.SetCreated(DateTime.UtcNow);
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.MarkUpdated();
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

