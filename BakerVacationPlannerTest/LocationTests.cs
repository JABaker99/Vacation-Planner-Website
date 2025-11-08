using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="Location"/> model class.
    /// Validates DataAnnotation attributes and property defaults.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class LocationTests
    {
        /// <summary>
        /// Helper method to perform DataAnnotation validation on a model.
        /// </summary>
        private static IList<ValidationResult> ValidateModel(Location model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void Location_DefaultConstructor_ShouldInitializeEmptyVacationsList()
        {
            var location = new Location();

            Assert.NotNull(location.Vacations);
            Assert.Empty(location.Vacations);
        }

        [Fact]
        public void Location_WithValidData_ShouldPassValidation()
        {
            var location = new Location
            {
                Id = 1,
                Name = "San Francisco"
            };

            var results = ValidateModel(location);

            Assert.Empty(results);
        }

        [Fact]
        public void Location_MissingName_ShouldFailValidation()
        {
            var location = new Location
            {
                Name = string.Empty
            };

            var results = ValidateModel(location);

            Assert.Contains(results, r => r.ErrorMessage == "Location name is required.");
        }

        [Fact]
        public void Location_NameTooLong_ShouldFailValidation()
        {
            var longName = new string('A', 201);
            var location = new Location
            {
                Name = longName
            };

            var results = ValidateModel(location);

            Assert.Contains(results, r => r.ErrorMessage == "Location name cannot exceed 200 characters.");
        }

        [Fact]
        public void Location_ShouldAllowAddingVacationsToList()
        {
            var location = new Location { Name = "Paris" };
            var vacation = new Vacation { Id = 5, LocationId = 1 };

            location.Vacations.Add(vacation);

            Assert.Single(location.Vacations);
            Assert.Equal(5, location.Vacations.First().Id);
        }
    }
}
