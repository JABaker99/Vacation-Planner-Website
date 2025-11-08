using System.Collections.Generic;
using BakerVacationPlanner.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="AddingThingsToDoViewModel"/> class.
    /// Validates initialization, collection handling, and basic data storage.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class AddingThingsToDoViewModelTests
    {
        [Fact]
        public void AddingThingsToDoViewModel_DefaultConstructor_ShouldInitializeEmptyCollections()
        {
            var vm = new AddingThingsToDoViewModel();

            Assert.NotNull(vm.SelectedActivityIds);
            Assert.Empty(vm.SelectedActivityIds);

            Assert.NotNull(vm.Activities);
            Assert.Empty(vm.Activities);

            Assert.Equal(string.Empty, vm.DestinationName);
        }

        [Fact]
        public void AddingThingsToDoViewModel_ShouldAllowSettingDestinationName()
        {
            var vm = new AddingThingsToDoViewModel
            {
                DestinationName = "Hawaii"
            };

            Assert.Equal("Hawaii", vm.DestinationName);
        }

        [Fact]
        public void AddingThingsToDoViewModel_ShouldAllowAddingSelectedActivities()
        {
            var vm = new AddingThingsToDoViewModel();

            vm.SelectedActivityIds.Add(1);
            vm.SelectedActivityIds.Add(2);
            vm.SelectedActivityIds.Add(3);

            Assert.Equal(3, vm.SelectedActivityIds.Count);
            Assert.Contains(1, vm.SelectedActivityIds);
            Assert.Contains(2, vm.SelectedActivityIds);
            Assert.Contains(3, vm.SelectedActivityIds);
        }

        [Fact]
        public void AddingThingsToDoViewModel_ShouldAllowAddingAvailableActivities()
        {
            var vm = new AddingThingsToDoViewModel();

            var item1 = new SelectListItem { Value = "1", Text = "Hiking" };
            var item2 = new SelectListItem { Value = "2", Text = "Kayaking" };

            vm.Activities.Add(item1);
            vm.Activities.Add(item2);

            Assert.Equal(2, vm.Activities.Count);
            Assert.Equal("Hiking", vm.Activities[0].Text);
            Assert.Equal("Kayaking", vm.Activities[1].Text);
        }

        [Fact]
        public void AddingThingsToDoViewModel_ShouldSupportMultiSelectionScenario()
        {
            var vm = new AddingThingsToDoViewModel
            {
                DestinationName = "Paris",
                SelectedActivityIds = new List<int> { 10, 20, 30 },
                Activities = new List<SelectListItem>
                {
                    new SelectListItem { Value = "10", Text = "Eiffel Tower Tour" },
                    new SelectListItem { Value = "20", Text = "Louvre Visit" },
                    new SelectListItem { Value = "30", Text = "Wine Tasting" }
                }
            };

            Assert.Equal("Paris", vm.DestinationName);
            Assert.Equal(3, vm.SelectedActivityIds.Count);
            Assert.Equal(3, vm.Activities.Count);

            Assert.Contains(vm.Activities, a => a.Text == "Eiffel Tower Tour");
            Assert.Contains(vm.SelectedActivityIds, id => id == 10);
        }
    }
}
