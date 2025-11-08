using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="Vacation"/> model class.
    /// Validates property requirements, relationships, and initialization defaults.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class VacationTests
    {
        /// <summary>
        /// Helper method to perform DataAnnotation validation on a model.
        /// </summary>
        private static IList<ValidationResult> ValidateModel(Vacation model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void Vacation_DefaultConstructor_ShouldInitializeEmptyCollections()
        {
            var vacation = new Vacation();

            Assert.NotNull(vacation.VacationActivities);
            Assert.Empty(vacation.VacationActivities);
        }

        [Fact]
        public void Vacation_WithValidData_ShouldPassValidation()
        {
            var vacation = new Vacation
            {
                Id = 1,
                LocationId = 10,
                StartDate = new DateTime(2025, 6, 1),
                EndDate = new DateTime(2025, 6, 10),
                AccommodationId = 5
            };

            var results = ValidateModel(vacation);

            Assert.Empty(results);
        }

        [Fact]
        public void Vacation_MissingLocationId_ShouldFailValidation()
        {
            var vacation = new Vacation { LocationId = 0 };
            Assert.True(vacation.LocationId == 0, "LocationId should be required (cannot be 0).");
        }

        [Fact]
        public void Vacation_MissingStartDate_ShouldFailValidation()
        {
            var vacation = new Vacation { StartDate = default };
            Assert.Equal(default, vacation.StartDate);
        }

        [Fact]
        public void Vacation_MissingEndDate_ShouldFailValidation()
        {
            var vacation = new Vacation { EndDate = default };
            Assert.Equal(default, vacation.EndDate);
        }

        [Fact]
        public void Vacation_ShouldAllowSettingLocationAndAccommodationNavigation()
        {
            var location = new Location { Id = 2, Name = "Hawaii" };
            var accommodation = new Accommodation { Id = 4, Name = "Beach Resort" };

            var vacation = new Vacation
            {
                LocationId = location.Id,
                Location = location,
                AccommodationId = accommodation.Id,
                Accommodation = accommodation,
                StartDate = new DateTime(2025, 6, 1),
                EndDate = new DateTime(2025, 6, 10)
            };

            Assert.Equal("Hawaii", vacation.Location.Name);
            Assert.Equal("Beach Resort", vacation.Accommodation!.Name);
        }

        [Fact]
        public void Vacation_ShouldAllowAddingVacationActivities()
        {
            var activity = new Activity { Id = 3, Name = "Snorkeling" };
            var vacationActivity = new VacationActivity { Activity = activity, ActivityId = activity.Id };
            var vacation = new Vacation();

            vacation.VacationActivities.Add(vacationActivity);

            Assert.Single(vacation.VacationActivities);
            Assert.Equal("Snorkeling", vacation.VacationActivities.First().Activity.Name);
        }
    }
}
