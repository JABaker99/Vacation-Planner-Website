using System;
using System.Collections.Generic;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="IndexViewModel"/> class.
    /// Validates paging, sorting, filtering, and default initialization logic.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class IndexViewModelTests
    {
        [Fact]
        public void IndexViewModel_DefaultConstructor_ShouldInitializeEmptyCollections()
        {
            var vm = new IndexViewModel();

            Assert.NotNull(vm.Rows);
            Assert.Empty(vm.Rows);

            Assert.NotNull(vm.Destinations);
            Assert.Empty(vm.Destinations);

            Assert.NotNull(vm.Years);
            Assert.Empty(vm.Years);
        }

        [Fact]
        public void IndexViewModel_DefaultValues_ShouldBeCorrect()
        {
            var vm = new IndexViewModel();

            Assert.Equal("Destination", vm.SortField);
            Assert.Equal("asc", vm.SortDir);
            Assert.Null(vm.FilterDestination);
            Assert.Null(vm.FilterYear);
            Assert.Equal(0, vm.Page);
            Assert.Equal(0, vm.PageSize);
            Assert.Equal(0, vm.TotalRows);
            Assert.Equal(0, vm.PageTotal);
        }

        [Fact]
        public void IndexViewModel_ShouldAllowSettingPagingAndFilterProperties()
        {
            var vm = new IndexViewModel
            {
                Page = 2,
                PageSize = 5,
                TotalRows = 25,
                FilterDestination = "Hawaii",
                FilterYear = 2024,
                SortField = "StartDate",
                SortDir = "desc"
            };

            Assert.Equal(2, vm.Page);
            Assert.Equal(5, vm.PageSize);
            Assert.Equal(25, vm.TotalRows);
            Assert.Equal("Hawaii", vm.FilterDestination);
            Assert.Equal(2024, vm.FilterYear);
            Assert.Equal("StartDate", vm.SortField);
            Assert.Equal("desc", vm.SortDir);
        }

        [Theory]
        [InlineData(20, 5, 4)]
        [InlineData(21, 5, 5)]
        [InlineData(7, 3, 3)]
        [InlineData(10, 10, 1)]
        public void IndexViewModel_TotalPages_ShouldCalculateCorrectly(int totalRows, int pageSize, int expectedPages)
        {
            var vm = new IndexViewModel
            {
                TotalRows = totalRows,
                PageSize = pageSize
            };

            Assert.Equal(expectedPages, vm.TotalPages);
        }

        [Fact]
        public void IndexViewModel_ShouldAllowAddingRowsAndFilterData()
        {
            var row = new IndexRow
            {
                VacationId = 1,
                Destination = "Rome",
                Accommodation = "Hotel Roma",
                ThingsToDo = "Colosseum Tour"
            };

            var vm = new IndexViewModel();

            vm.Rows.Add(row);
            vm.Destinations.Add("Rome");
            vm.Years.Add(2025);

            Assert.Single(vm.Rows);
            Assert.Single(vm.Destinations);
            Assert.Single(vm.Years);
            Assert.Equal("Rome", vm.Rows[0].Destination);
            Assert.Equal("Hotel Roma", vm.Rows[0].Accommodation);
            Assert.Equal("Colosseum Tour", vm.Rows[0].ThingsToDo);
        }

        [Theory]
        [InlineData("Destination", "asc")]
        [InlineData("Destination", "desc")]
        [InlineData("StartDate", "asc")]
        [InlineData("StartDate", "desc")]
        [InlineData("EndDate", "asc")]
        [InlineData("EndDate", "desc")]
        [InlineData("Accommodation", "asc")]
        [InlineData("Accommodation", "desc")]
        [InlineData("ThingsToDo", "asc")]
        [InlineData("ThingsToDo", "desc")]
        public void IndexViewModel_ShouldStoreSortFieldAndDirection(string sortField, string sortDir)
        {
            var vm = new IndexViewModel
            {
                SortField = sortField,
                SortDir = sortDir
            };

            Assert.Equal(sortField, vm.SortField);
            Assert.Equal(sortDir, vm.SortDir);
        }

        [Theory]
        [InlineData("Paris", 2023)]
        [InlineData("Tokyo", 2025)]
        [InlineData("New York", null)]
        [InlineData(null, 2024)]
        public void IndexViewModel_ShouldStoreAndReturnFilterValues(string? destination, int? year)
        {
            var vm = new IndexViewModel
            {
                FilterDestination = destination,
                FilterYear = year
            };

            Assert.Equal(destination, vm.FilterDestination);
            Assert.Equal(year, vm.FilterYear);
        }
    }
}
