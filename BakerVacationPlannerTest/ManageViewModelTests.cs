using System.Collections.Generic;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="ManageViewModel"/> class.
    /// Verifies default property initialization and that user input
    /// properties can be set and retrieved properly.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class ManageViewModelTests
    {
        [Fact]
        public void ManageViewModel_DefaultConstructor_ShouldInitializeEmptyLists()
        {
            var vm = new ManageViewModel();

            Assert.NotNull(vm.Destinations);
            Assert.Empty(vm.Destinations);

            Assert.NotNull(vm.Accommodations);
            Assert.Empty(vm.Accommodations);

            Assert.NotNull(vm.Activities);
            Assert.Empty(vm.Activities);
        }

        [Fact]
        public void ManageViewModel_ShouldAllowSettingSimpleProperties()
        {
            var vm = new ManageViewModel
            {
                Message = "Action completed successfully.",
                NewDestination = "Rome",
                NewAccommodationName = "Hotel Roma",
                NewAccommodationPhone = "555-1010",
                NewAccommodationEmail = "info@roma.com",
                NewActivity = "Wine Tasting",
                DeleteDestinationId = 10,
                DeleteAccommodationId = 5,
                DeleteActivityId = 3
            };

            Assert.Equal("Action completed successfully.", vm.Message);
            Assert.Equal("Rome", vm.NewDestination);
            Assert.Equal("Hotel Roma", vm.NewAccommodationName);
            Assert.Equal("555-1010", vm.NewAccommodationPhone);
            Assert.Equal("info@roma.com", vm.NewAccommodationEmail);
            Assert.Equal("Wine Tasting", vm.NewActivity);
            Assert.Equal(10, vm.DeleteDestinationId);
            Assert.Equal(5, vm.DeleteAccommodationId);
            Assert.Equal(3, vm.DeleteActivityId);
        }

        [Fact]
        public void ManageViewModel_ShouldAllowAddingToCollections()
        {
            var vm = new ManageViewModel();

            var loc = new Location { Id = 1, Name = "Paris" };
            var acc = new Accommodation { Id = 2, Name = "Eiffel Suites" };
            var act = new Activity { Id = 3, Name = "Sightseeing" };

            vm.Destinations.Add(loc);
            vm.Accommodations.Add(acc);
            vm.Activities.Add(act);

            Assert.Single(vm.Destinations);
            Assert.Single(vm.Accommodations);
            Assert.Single(vm.Activities);

            Assert.Equal("Paris", vm.Destinations[0].Name);
            Assert.Equal("Eiffel Suites", vm.Accommodations[0].Name);
            Assert.Equal("Sightseeing", vm.Activities[0].Name);
        }

        [Fact]
        public void ManageViewModel_DefaultStringProperties_ShouldBeNull()
        {
            var vm = new ManageViewModel();

            Assert.Null(vm.Message);
            Assert.Null(vm.NewDestination);
            Assert.Null(vm.NewAccommodationName);
            Assert.Null(vm.NewAccommodationPhone);
            Assert.Null(vm.NewAccommodationEmail);
            Assert.Null(vm.NewActivity);
        }

        [Fact]
        public void ManageViewModel_DefaultDeleteIds_ShouldBeNull()
        {
            var vm = new ManageViewModel();

            Assert.Null(vm.DeleteDestinationId);
            Assert.Null(vm.DeleteAccommodationId);
            Assert.Null(vm.DeleteActivityId);
        }
    }
}
