using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BakerVacationPlanner.Controllers;
using BakerVacationPlanner.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="AddingVacationController"/>.
    /// Verifies two-step Add Vacation flow, TempData handling,
    /// validation, and persistence.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class AddingVacationControllerTests
    {
        private static VacationPlannerContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<VacationPlannerContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            var context = new VacationPlannerContext(options);

            context.Locations.AddRange(
                new Location { Id = 1, Name = "Hawaii" },
                new Location { Id = 2, Name = "Alaska" });

            context.Accommodations.AddRange(
                new Accommodation { Id = 1, Name = "Beach Resort", Phone = "555-1234" },
                new Accommodation { Id = 2, Name = "Snow Lodge", Phone = "555-5678" });

            context.Activities.AddRange(
                new Activity { Id = 1, Name = "Surfing" },
                new Activity { Id = 2, Name = "Skiing" });

            context.SaveChanges();
            return context;
        }
        private static void SetupTempData(Controller controller)
        {
            var tempData = new TempDataDictionary(
                new DefaultHttpContext(),
                MockTempDataProvider.Instance);
            controller.TempData = tempData;
        }

        [Fact]
        public async Task Step1_Get_ShouldReturnListsAndDefaults()
        {
            using var context = CreateContext(nameof(Step1_Get_ShouldReturnListsAndDefaults));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);

            var result = await controller.AddingVacationDetails() as ViewResult;
            var model = Assert.IsType<AddingVacationDetailsViewModel>(result!.Model);

            Assert.NotEmpty(model.Destinations);
            Assert.NotEmpty(model.Accommodations);
            Assert.Equal(DateTime.Today, model.StartDate.Date);
            Assert.Equal(DateTime.Today, model.EndDate.Date);
        }

        [Fact]
        public async Task Step1_Post_InvalidModel_ShouldReturnSameView()
        {
            using var context = CreateContext(nameof(Step1_Post_InvalidModel_ShouldReturnSameView));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);

            var vm = new AddingVacationDetailsViewModel
            {
                DestinationId = null,
                AccommodationId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(3)
            };
            controller.ModelState.AddModelError("DestinationId", "Required");

            var result = await controller.AddingVacationDetails(vm);

            var view = Assert.IsType<ViewResult>(result);
            Assert.IsType<AddingVacationDetailsViewModel>(view.Model);
        }

        [Fact]
        public async Task Step1_Post_ValidModel_ShouldStoreDraftAndRedirect()
        {
            using var context = CreateContext(nameof(Step1_Post_ValidModel_ShouldStoreDraftAndRedirect));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);

            var vm = new AddingVacationDetailsViewModel
            {
                DestinationId = 1,
                AccommodationId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(2)
            };

            var result = await controller.AddingVacationDetails(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal(nameof(AddingVacationController.AddingThingsToDo), redirect.ActionName);
            Assert.True(controller.TempData.ContainsKey("NewVacationDraft"));
        }

        [Fact]
        public void Step1_Cancel_ShouldClearTempDataAndRedirect()
        {
            using var context = CreateContext(nameof(Step1_Cancel_ShouldClearTempDataAndRedirect));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);
            controller.TempData["NewVacationDraft"] = "someDraft";

            var result = controller.CancelFromStep1();
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.Equal("Add Vacation canceled on step 1 — nothing was saved.", controller.TempData["Message"]);
        }

        [Fact]
        public async Task Step2_Get_ShouldLoadActivities_WhenDraftExists()
        {
            using var context = CreateContext(nameof(Step2_Get_ShouldLoadActivities_WhenDraftExists));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);

            controller.TempData["NewVacationDraft"] = System.Text.Json.JsonSerializer.Serialize(new
            {
                DestinationId = 1,
                AccommodationId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(2)
            });

            var result = await controller.AddingThingsToDo() as ViewResult;
            var model = Assert.IsType<AddingThingsToDoViewModel>(result!.Model);

            Assert.Equal("Hawaii", model.DestinationName);
            Assert.NotEmpty(model.Activities);
        }

        [Fact]
        public async Task Step2_Get_ShouldRedirect_WhenDraftMissing()
        {
            using var context = CreateContext(nameof(Step2_Get_ShouldRedirect_WhenDraftMissing));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);

            var result = await controller.AddingThingsToDo();

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(AddingVacationController.AddingVacationDetails), redirect.ActionName);
            Assert.Equal("Your draft was not found. Please start again.", controller.TempData["Message"]);
        }

        [Fact]
        public async Task Step2_SaveFinal_ShouldInsertVacationAndClearDraft()
        {
            using var context = CreateContext(nameof(Step2_SaveFinal_ShouldInsertVacationAndClearDraft));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);

            controller.TempData["NewVacationDraft"] = System.Text.Json.JsonSerializer.Serialize(new
            {
                DestinationId = 1,
                AccommodationId = 1,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(3)
            });

            var vm = new AddingThingsToDoViewModel
            {
                SelectedActivityIds = new List<int> { 1, 2 }
            };

            var result = await controller.SaveFinal(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.Equal("Vacation saved successfully.", controller.TempData["Message"]);

            Assert.Equal(1, context.Vacations.Count());
            var vacation = context.Vacations.Include(v => v.VacationActivities).First();
            Assert.Equal(2, vacation.VacationActivities.Count);
        }

        [Fact]
        public async Task Step2_SaveFinal_ShouldRedirect_WhenDraftMissing()
        {
            using var context = CreateContext(nameof(Step2_SaveFinal_ShouldRedirect_WhenDraftMissing));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);

            var vm = new AddingThingsToDoViewModel();

            var result = await controller.SaveFinal(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal(nameof(AddingVacationController.AddingVacationDetails), redirect.ActionName);
            Assert.Equal("Your draft was not found. Please start again.", controller.TempData["Message"]);
        }

        [Fact]
        public void Step2_Cancel_ShouldClearTempDataAndRedirect()
        {
            using var context = CreateContext(nameof(Step2_Cancel_ShouldClearTempDataAndRedirect));
            var controller = new AddingVacationController(context);
            SetupTempData(controller);
            controller.TempData["NewVacationDraft"] = "exists";

            var result = controller.CancelFromStep2();
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.Equal("Add Vacation canceled on step 2 — nothing was saved.", controller.TempData["Message"]);
        }
    }

    internal sealed class MockTempDataProvider : ITempDataProvider
    {
        public static readonly MockTempDataProvider Instance = new();
        public IDictionary<string, object?> LoadTempData(HttpContext context) => new Dictionary<string, object?>();
        public void SaveTempData(HttpContext context, IDictionary<string, object?> values) { }
    }
}
