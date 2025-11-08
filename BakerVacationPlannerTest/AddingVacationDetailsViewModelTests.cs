using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BakerVacationPlanner.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="AddingVacationDetailsViewModel"/> class.
    /// Validates property defaults, initialization, and DataAnnotation rules.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class AddingVacationDetailsViewModelTests
    {
        /// <summary>
        /// Helper method to run DataAnnotation validation on a model.
        /// </summary>
        private static IList<ValidationResult> ValidateModel(AddingVacationDetailsViewModel model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void AddingVacationDetailsViewModel_DefaultConstructor_ShouldInitializeEmptyListsAndDates()
        {
            var vm = new AddingVacationDetailsViewModel();

            Assert.NotNull(vm.Destinations);
            Assert.Empty(vm.Destinations);

            Assert.NotNull(vm.Accommodations);
            Assert.Empty(vm.Accommodations);

            Assert.Equal(DateTime.Today, vm.StartDate);
            Assert.Equal(DateTime.Today, vm.EndDate);
        }

        [Fact]
        public void AddingVacationDetailsViewModel_ValidData_ShouldPassValidation()
        {
            var vm = new AddingVacationDetailsViewModel
            {
                DestinationId = 1,
                AccommodationId = 2,
                StartDate = new DateTime(2025, 6, 1),
                EndDate = new DateTime(2025, 6, 10)
            };

            var results = ValidateModel(vm);

            Assert.Empty(results);
        }

        [Fact]
        public void AddingVacationDetailsViewModel_MissingDestination_ShouldFailValidation()
        {
            var vm = new AddingVacationDetailsViewModel
            {
                DestinationId = null,
                AccommodationId = 2,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1)
            };

            var results = ValidateModel(vm);

            Assert.Contains(results, r => r.MemberNames.Contains(nameof(vm.DestinationId)));
        }

        [Fact]
        public void AddingVacationDetailsViewModel_MissingAccommodation_ShouldFailValidation()
        {
            var vm = new AddingVacationDetailsViewModel
            {
                DestinationId = 1,
                AccommodationId = null,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1)
            };

            var results = ValidateModel(vm);

            Assert.Contains(results, r => r.MemberNames.Contains(nameof(vm.AccommodationId)));
        }

        [Fact]
        public void AddingVacationDetailsViewModel_ShouldAllowAddingToDropdownLists()
        {
            var vm = new AddingVacationDetailsViewModel();

            var destinationItem = new SelectListItem { Value = "1", Text = "Paris" };
            var accommodationItem = new SelectListItem { Value = "2", Text = "Eiffel Hotel" };

            vm.Destinations.Add(destinationItem);
            vm.Accommodations.Add(accommodationItem);

            Assert.Single(vm.Destinations);
            Assert.Single(vm.Accommodations);
            Assert.Equal("Paris", vm.Destinations[0].Text);
            Assert.Equal("Eiffel Hotel", vm.Accommodations[0].Text);
        }

        [Fact]
        public void AddingVacationDetailsViewModel_ShouldAllowSettingDateProperties()
        {
            var start = new DateTime(2025, 7, 1);
            var end = new DateTime(2025, 7, 15);

            var vm = new AddingVacationDetailsViewModel
            {
                DestinationId = 3,
                AccommodationId = 5,
                StartDate = start,
                EndDate = end
            };

            Assert.Equal(start, vm.StartDate);
            Assert.Equal(end, vm.EndDate);
            Assert.True(vm.EndDate > vm.StartDate);
        }
    }
}
