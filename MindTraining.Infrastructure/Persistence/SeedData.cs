using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MindTraining.Domain.Entities;
using MindTraining.Infrastructure.Identity;

namespace MindTraining.Infrastructure.Persistence;

internal static class SeedData
{
    public static void Seed(ModelBuilder builder)
    {
        var seedTimestamp = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var adminUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        var adminRole = new IdentityRole<Guid>
        {
            Id = adminRoleId,
            Name = "Admin",
            NormalizedName = "ADMIN",
            ConcurrencyStamp = Guid.Parse("33333333-3333-3333-3333-333333333333").ToString()
        };

        var adminUser = new ApplicationUser
        {
            Id = adminUserId,
            UserName = "admin",
            NormalizedUserName = "ADMIN",
            Email = "admin@mindtraining.local",
            NormalizedEmail = "ADMIN@MINDTRAINING.LOCAL",
            EmailConfirmed = true,
            SecurityStamp = Guid.Parse("44444444-4444-4444-4444-444444444444").ToString(),
            ConcurrencyStamp = Guid.Parse("55555555-5555-5555-5555-555555555555").ToString(),
            DisplayName = "MindTraining Admin",
            AvatarUrl = null,
            PhoneNumberConfirmed = false,
            TwoFactorEnabled = false,
            LockoutEnabled = false,
            AccessFailedCount = 0
        };

        adminUser.PasswordHash = "AQAAAAIAAYagAAAAEKjeD8a/Q7x0Mz+mmjPcwpcu/hYMYxfUU03mfsA+Z7vQLUFDjz6Be7gvlKHrl4hzjw==";

        builder.Entity<IdentityRole<Guid>>().HasData(adminRole);
        builder.Entity<ApplicationUser>().HasData(adminUser);
        builder.Entity<IdentityUserRole<Guid>>().HasData(new IdentityUserRole<Guid>
        {
            RoleId = adminRoleId,
            UserId = adminUserId
        });

        var courseId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
        var course = new Course(
            "אימון מנטלי למטפלים",
            "mind-coaching-foundations",
            "מסלול מקיף ללמידת עקרונות האימון המנטלי.",
            "<p>מסלול עומק המשלב תאוריה ותרגול מעשי.</p>",
            24,
            true,
            12,
            1890m,
            "https://cdn.example.com/images/course-thumb.jpg",
            "https://youtu.be/sample")
        {
            Id = courseId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            OrderIndex = 1,
            IsEnabled = true,
            ThumbnailAltHe = "תמונת קורס אימון מנטלי למטפלים"
        };

        var objective1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
        var objective2Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3");

        var objective1 = new CourseObjective("להבין את יסודות האימון המנטלי.", 1, courseId)
        {
            Id = objective1Id,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            Slug = "course-objective-1",
            OrderIndex = 1,
            IsEnabled = true
        };

        var objective2 = new CourseObjective("לתרגל כלי עבודה פרקטיים עם לקוחות.", 2, courseId)
        {
            Id = objective2Id,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            Slug = "course-objective-2",
            OrderIndex = 2,
            IsEnabled = true
        };

        var video1Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
        var freeVideo = new FreeVideo(
            "מבוא לאימון מנטלי",
            "free-video-intro",
            "<p>סרטון חינם עם טעימה מהקורס.</p>",
            "YOUTUBE1234",
            1)
        {
            Id = video1Id,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            OrderIndex = 1,
            IsEnabled = true
        };

        var cohortId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1");
        var cohort = new TrainingCohort(
            "מחזור אביב 2025",
            "cohort-spring-2025",
            "קבוצה בת 8 מפגשים שבועיים.",
            new DateOnly(2025, 4, 7),
            new DateOnly(2025, 6, 2),
            DayOfWeek.Monday,
            new TimeOnly(17, 0),
            new TimeOnly(19, 0),
            1990m,
            1190m,
            650m,
            "https://mindtraining.co/signup",
            "https://discord.gg/mindtraining",
            "https://cdn.example.com/bonus.pdf")
        {
            Id = cohortId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            OrderIndex = 1,
            IsEnabled = true
        };

        var testimonialId = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd1");
        var testimonial = new Testimonial(
            "נעה כהן",
            "פסיכולוגית קלינית",
            "הקורס העניק לי כלים יישומיים שעזרו לי בעבודה עם מטופלים.",
            "https://cdn.example.com/avatars/noa.jpg",
            courseId,
            cohortId)
        {
            Id = testimonialId,
            Slug = "testimonial-noa-cohen",
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            OrderIndex = 1,
            IsEnabled = true
        };

        var pageSectionId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1");
        var pageSection = new PageSection("home", "hero", "home-hero-section")
        {
            Id = pageSectionId,
            TitleHe = "המסע שלך לצמיחה מנטלית מתחיל כאן",
            SubtitleHe = "כלים פרקטיים למאמנים ומטפלים",
            BodyHe = "<p>הצטרפו אלינו לחוויה לימודית מעשירה.</p>",
            MediaUrl = "https://cdn.example.com/images/hero.jpg",
            ButtonTextHe = "גלה עוד",
            ButtonLink = "/courses",
            JsonPayload = null,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            OrderIndex = 1,
            IsEnabled = true
        };

        var headerMenuId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff1");
        var headerMenu = new MenuItem("קורסים", "/courses", "header", false, "header-courses", 1)
        {
            Id = headerMenuId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            IsEnabled = true
        };

        var footerMenuId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff2");
        var footerMenu = new MenuItem("צור קשר", "/contact", "footer", false, "footer-contact", 1)
        {
            Id = footerMenuId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            IsEnabled = true
        };

        var logoSettingId = Guid.Parse("99999999-9999-9999-9999-999999999991");
        var logoSetting = new SiteSetting("site.logoUrl", "https://cdn.example.com/logo.svg")
        {
            Id = logoSettingId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            IsEnabled = true,
            OrderIndex = 0
        };

        var gaSettingId = Guid.Parse("99999999-9999-9999-9999-999999999992");
        var gaSetting = new SiteSetting("analytics.googleId", "G-XXXXYYYY")
        {
            Id = gaSettingId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            IsEnabled = true,
            OrderIndex = 0
        };

        var mediaAssetId = Guid.Parse("12121212-1212-1212-1212-121212121212");
        var mediaAsset = new MediaAsset(
            "intro-banner.jpg",
            "https://cdn.example.com/images/intro-banner.jpg",
            "image/jpeg",
            245678,
            "באנר ראשי",
            1920,
            1080,
            "media-intro-banner")
        {
            Id = mediaAssetId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            IsEnabled = true,
            OrderIndex = 1
        };

        var subscriberId = Guid.Parse("13131313-1313-1313-1313-131313131313");
        var subscriber = new NewsletterSubscriber(
            "subscriber@mindtraining.local",
            seedTimestamp,
            true,
            null,
            "subscriber-mindtraining")
        {
            Id = subscriberId,
            CreatedOn = seedTimestamp,
            UpdatedOn = null,
            IsEnabled = true
        };

        builder.Entity<Course>().HasData(course);
        builder.Entity<CourseObjective>().HasData(objective1, objective2);
        builder.Entity<FreeVideo>().HasData(freeVideo);
        builder.Entity<TrainingCohort>().HasData(cohort);
        builder.Entity<Testimonial>().HasData(testimonial);
        builder.Entity<PageSection>().HasData(pageSection);
        builder.Entity<MenuItem>().HasData(headerMenu, footerMenu);
        builder.Entity<SiteSetting>().HasData(logoSetting, gaSetting);
        builder.Entity<MediaAsset>().HasData(mediaAsset);
        builder.Entity<NewsletterSubscriber>().HasData(subscriber);
    }
}

