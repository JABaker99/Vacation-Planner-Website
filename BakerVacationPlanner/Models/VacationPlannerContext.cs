using Microsoft.EntityFrameworkCore;
using System;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// EF Core context for the Vacation Planner application.
    /// Configures entity relationships and seed data.
    /// </summary>
    public class VacationPlannerContext : DbContext
    {
        public VacationPlannerContext(DbContextOptions<VacationPlannerContext> options)
            : base(options) { }

        public DbSet<Location> Locations { get; set; }
        public DbSet<Accommodation> Accommodations { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Vacation> Vacations { get; set; }
        public DbSet<VacationActivity> VacationActivities { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Vacation>()
                .HasOne(v => v.Location)
                .WithMany(l => l.Vacations)
                .HasForeignKey(v => v.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Vacation>()
                .HasOne(v => v.Accommodation)
                .WithMany(a => a.Vacations)
                .HasForeignKey(v => v.AccommodationId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<VacationActivity>()
                .HasKey(va => new { va.VacationId, va.ActivityId });

            builder.Entity<VacationActivity>()
                .HasOne(va => va.Vacation)
                .WithMany(v => v.VacationActivities)
                .HasForeignKey(va => va.VacationId);

            builder.Entity<VacationActivity>()
                .HasOne(va => va.Activity)
                .WithMany(a => a.VacationActivities)
                .HasForeignKey(va => va.ActivityId);

            builder.Entity<Accommodation>(entity =>
            {
                entity.Property(a => a.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(a => a.Phone)
                      .HasMaxLength(50)
                      .IsRequired(false);

                entity.Property(a => a.Email)
                      .HasMaxLength(200)
                      .IsRequired(false);
            });

            Seed(builder);
        }

        private void Seed(ModelBuilder b)
        {
            b.Entity<Location>().HasData(
                new Location { Id = 1, Name = "San Francisco" },
                new Location { Id = 2, Name = "New York City" }
            );

            b.Entity<Accommodation>().HasData(
                new Accommodation { Id = 1, Name = "Seaside Hotel", Phone = "555-0001", Email = "info@seaside.com" },
                new Accommodation { Id = 2, Name = "Mountain Lodge", Phone = "555-0002", Email = "stay@mountain.com" },
                new Accommodation { Id = 3, Name = "City BnB", Phone = "555-0003", Email = "hello@citybnb.com" }
            );

            b.Entity<Activity>().HasData(
                new Activity { Id = 1, Name = "City Tour" },
                new Activity { Id = 2, Name = "Hiking" },
                new Activity { Id = 3, Name = "Museum Visit" },
                new Activity { Id = 4, Name = "Wine Tasting" }
            );

            b.Entity<Vacation>().HasData(
                new Vacation { Id = 1, LocationId = 1, AccommodationId = 1, StartDate = new DateTime(2024, 7, 1), EndDate = new DateTime(2024, 7, 7) },
                new Vacation { Id = 2, LocationId = 2, AccommodationId = 3, StartDate = new DateTime(2024, 10, 10), EndDate = new DateTime(2024, 10, 15) }
            );

            b.Entity<VacationActivity>().HasData(
                new VacationActivity { VacationId = 1, ActivityId = 1 },
                new VacationActivity { VacationId = 1, ActivityId = 2 },
                new VacationActivity { VacationId = 2, ActivityId = 3 }
            );
        }
    }
}
