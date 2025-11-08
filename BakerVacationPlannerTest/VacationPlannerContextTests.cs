using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="VacationPlannerContext"/> class.
    /// Verifies entity relationships and seed data initialization.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class VacationPlannerContextTests
    {
        /// <summary>
        /// Helper method to create an in-memory EF Core context for testing.
        /// </summary>
        private static VacationPlannerContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<VacationPlannerContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var context = new VacationPlannerContext(options);

            context.Database.EnsureCreated();

            return context;
        }

        [Fact]
        public void Context_ShouldContainSeededLocations()
        {
            using var context = CreateContext(nameof(Context_ShouldContainSeededLocations));

            var locations = context.Locations.ToList();

            Assert.True(locations.Count >= 2);
            Assert.Contains(locations, l => l.Name == "San Francisco");
            Assert.Contains(locations, l => l.Name == "New York City");
        }

        [Fact]
        public void Context_ShouldContainSeededAccommodations()
        {
            using var context = CreateContext(nameof(Context_ShouldContainSeededAccommodations));

            var accommodations = context.Accommodations.ToList();

            Assert.True(accommodations.Count >= 3);
            Assert.Contains(accommodations, a => a.Name == "Seaside Hotel");
            Assert.Contains(accommodations, a => a.Email == "stay@mountain.com");
        }

        [Fact]
        public void Context_ShouldContainSeededActivities()
        {
            using var context = CreateContext(nameof(Context_ShouldContainSeededActivities));

            var activities = context.Activities.ToList();

            Assert.Equal(4, activities.Count);
            Assert.Contains(activities, a => a.Name == "City Tour");
            Assert.Contains(activities, a => a.Name == "Wine Tasting");
        }

        [Fact]
        public void Context_ShouldContainSeededVacations()
        {
            using var context = CreateContext(nameof(Context_ShouldContainSeededVacations));

            var vacations = context.Vacations
                .Include(v => v.Location)
                .Include(v => v.Accommodation)
                .ToList();

            Assert.Equal(2, vacations.Count);
            Assert.Contains(vacations, v => v.LocationId == 1 && v.AccommodationId == 1);
            Assert.Contains(vacations, v => v.LocationId == 2 && v.AccommodationId == 3);
        }

        [Fact]
        public void Context_ShouldContainSeededVacationActivities()
        {
            using var context = CreateContext(nameof(Context_ShouldContainSeededVacationActivities));

            var vacationActivities = context.VacationActivities.ToList();

            Assert.True(vacationActivities.Count >= 3);
            Assert.Contains(vacationActivities, va => va.VacationId == 1 && va.ActivityId == 1);
            Assert.Contains(vacationActivities, va => va.VacationId == 2 && va.ActivityId == 3);
        }

        [Fact]
        public void Model_ShouldHaveCompositeKey_ForVacationActivity()
        {
            using var context = CreateContext(nameof(Model_ShouldHaveCompositeKey_ForVacationActivity));
            var model = context.Model;
            
            var entity = model.FindEntityType(typeof(VacationActivity));
            var key = entity.FindPrimaryKey();

            Assert.Equal(2, key.Properties.Count);
            Assert.Contains(key.Properties, p => p.Name == "VacationId");
            Assert.Contains(key.Properties, p => p.Name == "ActivityId");
        }

        [Fact]
        public void Model_ShouldUseDeleteBehaviorRestrict_ForLocation()
        {
            using var context = CreateContext(nameof(Model_ShouldUseDeleteBehaviorRestrict_ForLocation));
            var model = context.Model;

            var relationship = model
                .FindEntityType(typeof(Vacation))
                .GetForeignKeys()
                .FirstOrDefault(fk => fk.PrincipalEntityType.ClrType == typeof(Location));

            Assert.NotNull(relationship);
            Assert.Equal(DeleteBehavior.Restrict, relationship.DeleteBehavior);
        }

        [Fact]
        public void Model_ShouldUseDeleteBehaviorSetNull_ForAccommodation()
        {
            using var context = CreateContext(nameof(Model_ShouldUseDeleteBehaviorSetNull_ForAccommodation));
            var model = context.Model;

            var relationship = model
                .FindEntityType(typeof(Vacation))
                .GetForeignKeys()
                .FirstOrDefault(fk => fk.PrincipalEntityType.ClrType == typeof(Accommodation));

            Assert.NotNull(relationship);
            Assert.Equal(DeleteBehavior.SetNull, relationship.DeleteBehavior);
        }
    }
}
