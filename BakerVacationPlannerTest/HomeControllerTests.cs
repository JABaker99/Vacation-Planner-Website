using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BakerVacationPlanner.Controllers;
using BakerVacationPlanner.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="HomeController"/> class.
    /// Validates filtering, sorting, paging, and deletion behavior
    /// using an in-memory EF Core database.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class HomeControllerTests
    {
        private static VacationPlannerContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<VacationPlannerContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var context = new VacationPlannerContext(options);

            var location1 = new Location { Id = 1, Name = "Paris" };
            var location2 = new Location { Id = 2, Name = "Tokyo" };
            var acc1 = new Accommodation { Id = 1, Name = "Hotel Lumiere", Phone = "123" };
            var acc2 = new Accommodation { Id = 2, Name = "Sakura Inn", Phone = "456" };
            var act1 = new Activity { Id = 1, Name = "Museum" };
            var act2 = new Activity { Id = 2, Name = "Hiking" };

            var vac1 = new Vacation
            {
                Id = 1,
                Location = location1,
                Accommodation = acc1,
                LocationId = 1,
                AccommodationId = 1,
                StartDate = new DateTime(2024, 6, 1),
                EndDate = new DateTime(2024, 6, 10),
                VacationActivities = new List<VacationActivity>
                {
                    new VacationActivity { Activity = act1, ActivityId = 1, VacationId = 1 }
                }
            };
            var vac2 = new Vacation
            {
                Id = 2,
                Location = location2,
                Accommodation = acc2,
                LocationId = 2,
                AccommodationId = 2,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 1, 5),
                VacationActivities = new List<VacationActivity>
                {
                    new VacationActivity { Activity = act2, ActivityId = 2, VacationId = 2 }
                }
            };

            context.AddRange(location1, location2, acc1, acc2, act1, act2, vac1, vac2);
            context.SaveChanges();
            return context;
        }

        private static void SetupTempData(Controller controller)
        {
            controller.TempData = new TempDataDictionary(
                new DefaultHttpContext(),
                MockTempDataProvider.Instance);
        }

        private class FailingVacationContext : VacationPlannerContext
        {
            public FailingVacationContext(DbContextOptions<VacationPlannerContext> options)
                : base(options) { }

            public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            {
                throw new DbUpdateException("Simulated database failure", (Exception?)null);
            }
        }

        [Fact]
        public async Task Index_ShouldReturnAllVacations_WhenNoFiltersApplied()
        {
            using var context = CreateContext(nameof(Index_ShouldReturnAllVacations_WhenNoFiltersApplied));
            var controller = new HomeController(context);
            SetupTempData(controller);

            var result = await controller.Index() as ViewResult;
            var model = Assert.IsType<IndexViewModel>(result!.Model);

            Assert.Equal(2, model.TotalRows);
            Assert.Equal(2, model.Rows.Count);
        }

        [Fact]
        public async Task Index_ShouldFilterByDestination()
        {
            using var context = CreateContext(nameof(Index_ShouldFilterByDestination));
            var controller = new HomeController(context);
            SetupTempData(controller);

            var result = await controller.Index(Destination: "Paris") as ViewResult;
            var model = Assert.IsType<IndexViewModel>(result!.Model);

            Assert.Single(model.Rows);
            Assert.Contains("Paris", model.Rows[0].Destination);
        }

        [Fact]
        public async Task Index_ShouldFilterByYear()
        {
            using var context = CreateContext(nameof(Index_ShouldFilterByYear));
            var controller = new HomeController(context);
            SetupTempData(controller);

            var result = await controller.Index(Year: 2025) as ViewResult;
            var model = Assert.IsType<IndexViewModel>(result!.Model);

            Assert.Single(model.Rows);
            Assert.Contains("Tokyo", model.Rows[0].Destination);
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
        public async Task Index_ShouldSortCorrectly(string sortField, string sortDir)
        {
            using var context = CreateContext($"{sortField}_{sortDir}");
            var controller = new HomeController(context);
            SetupTempData(controller);

            var result = await controller.Index(sortField: sortField, sortDir: sortDir) as ViewResult;
            var model = Assert.IsType<IndexViewModel>(result!.Model);

            Assert.Equal(2, model.Rows.Count);
            Assert.Equal(sortField, model.SortField);
            Assert.Equal(sortDir, model.SortDir);
        }

        [Fact]
        public async Task Index_ShouldPaginateResults()
        {
            using var context = CreateContext(nameof(Index_ShouldPaginateResults));
            var controller = new HomeController(context);
            SetupTempData(controller);

            var result = await controller.Index(page: 1, pageSize: 1) as ViewResult;
            var model = Assert.IsType<IndexViewModel>(result!.Model);

            Assert.Single(model.Rows);
            Assert.Equal(1, model.Page);
            Assert.Equal(1, model.PageSize);
            Assert.Equal(2, model.TotalRows);
        }

        [Fact]
        public async Task DeleteVacation_ShouldRemoveVacation_WhenExists()
        {
            using var context = CreateContext(nameof(DeleteVacation_ShouldRemoveVacation_WhenExists));
            var controller = new HomeController(context);
            SetupTempData(controller);

            var result = await controller.DeleteVacation(1);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Null(await context.Vacations.FindAsync(1));
        }

        [Fact]
        public async Task DeleteVacation_ShouldHandleMissingVacation()
        {
            using var context = CreateContext(nameof(DeleteVacation_ShouldHandleMissingVacation));
            var controller = new HomeController(context);
            SetupTempData(controller);

            var result = await controller.DeleteVacation(999);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("The selected vacation could not be found.", controller.TempData["Message"]);
        }

        [Fact]
        public async Task DeleteVacation_ShouldHandleDbUpdateException()
        {
            var options = new DbContextOptionsBuilder<VacationPlannerContext>()
                .UseInMemoryDatabase(nameof(DeleteVacation_ShouldHandleDbUpdateException))
                .Options;

            var baseContext = new VacationPlannerContext(options);
            baseContext.Locations.Add(new Location { Id = 1, Name = "Rome" });
            baseContext.Vacations.Add(new Vacation
            {
                Id = 1,
                LocationId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(3)
            });
            await baseContext.SaveChangesAsync();

            var failingContext = new FailingVacationContext(options);

            var controller = new HomeController(failingContext);
            SetupTempData(controller);

            var result = await controller.DeleteVacation(1);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Unable to delete the selected vacation because it is referenced by other data.",
                controller.TempData["Message"]);

            await failingContext.DisposeAsync();
        }


    }
}
