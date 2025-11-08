using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="Activity"/> model class.
    /// Verifies DataAnnotation validation and navigation behavior.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class ActivityTests
    {
        /// <summary>
        /// Helper method to validate a model using DataAnnotations.
        /// </summary>
        private static IList<ValidationResult> ValidateModel(Activity model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void Activity_DefaultConstructor_ShouldInitializeEmptyCollection()
        {
            var activity = new Activity();

            Assert.NotNull(activity.VacationActivities);
            Assert.Empty(activity.VacationActivities);
            Assert.Equal(string.Empty, activity.Name);
        }

        [Fact]
        public void Activity_WithValidData_ShouldPassValidation()
        {
            var activity = new Activity
            {
                Id = 1,
                Name = "Kayaking Adventure"
            };

            var results = ValidateModel(activity);

            Assert.Empty(results);
        }

        [Fact]
        public void Activity_MissingName_ShouldFailValidation()
        {
            var activity = new Activity
            {
                Name = string.Empty
            };

            var results = ValidateModel(activity);

            Assert.Contains(results, r => r.ErrorMessage == "Activity name is required.");
        }

        [Fact]
        public void Activity_NameTooLong_ShouldFailValidation()
        {
            var longName = new string('A', 201);
            var activity = new Activity
            {
                Name = longName
            };

            var results = ValidateModel(activity);

            Assert.Contains(results, r => r.ErrorMessage == "Activity name cannot exceed 200 characters.");
        }

        [Fact]
        public void Activity_ShouldAllowAddingVacationActivities()
        {
            var activity = new Activity { Id = 5, Name = "Snorkeling" };
            var vacationActivity = new VacationActivity { ActivityId = 5, VacationId = 2 };

            activity.VacationActivities.Add(vacationActivity);

            Assert.Single(activity.VacationActivities);
            Assert.Equal(2, activity.VacationActivities.First().VacationId);
        }
    }
}
