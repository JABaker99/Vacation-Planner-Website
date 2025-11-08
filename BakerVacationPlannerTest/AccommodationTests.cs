using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="Accommodation"/> model class.
    /// Ensures validation attributes and property behaviors are enforced correctly.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class AccommodationTests
    {
        /// <summary>
        /// Helper method that performs DataAnnotation validation for a given model.
        /// </summary>
        /// <param name="model">The Accommodation instance to validate.</param>
        /// <returns>A collection of validation results.</returns>
        private static IList<ValidationResult> ValidateModel(Accommodation model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void Accommodation_WithValidData_ShouldPassValidation()
        {
            var model = new Accommodation
            {
                Id = 1,
                Name = "Hotel Sunshine",
                Phone = "555-123-4567",
                Email = "contact@hotel.com"
            };

            var results = ValidateModel(model);

            Assert.Empty(results);
        }

        [Fact]
        public void Accommodation_MissingName_ShouldFailValidation()
        {
            var model = new Accommodation
            {
                Phone = "555-123-4567"
            };

            var results = ValidateModel(model);

            Assert.Contains(results, r => r.ErrorMessage == "Accommodation name is required.");
        }

        [Fact]
        public void Accommodation_InvalidPhoneFormat_ShouldFailValidation()
        {
            var model = new Accommodation
            {
                Name = "Sunset Lodge",
                Phone = "INVALID_PHONE"
            };

            var results = ValidateModel(model);

            Assert.Contains(results, r => r.ErrorMessage!.Contains("valid phone number", StringComparison.OrdinalIgnoreCase));
        }

        [Theory]
        [InlineData("not_an_email")]
        [InlineData("name@domain@another.com")]
        public void Accommodation_InvalidEmail_ShouldFailValidation(string badEmail)
        {
            var model = new Accommodation
            {
                Name = "Lakeside Inn",
                Phone = "555-987-6543",
                Email = badEmail
            };

            var results = ValidateModel(model);

            Assert.Contains(results, r =>
                r.ErrorMessage != null &&
                r.ErrorMessage.Contains("valid email", StringComparison.OrdinalIgnoreCase));
        }



        [Fact]
        public void Accommodation_WithNoEmail_ShouldBeValid()
        {
            var model = new Accommodation
            {
                Name = "Cabin Retreat",
                Phone = "555-111-2222"
            };

            var results = ValidateModel(model);

            Assert.Empty(results);
        }
    }
}
