using System;
using System.Linq;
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
    /// Unit tests for the <see cref="ManageController"/> class.
    /// Validates add and delete logic for destinations, accommodations, and activities.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class ManageControllerTests
    {
        private static VacationPlannerContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<VacationPlannerContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            var context = new VacationPlannerContext(options);

            context.Locations.AddRange(
                new Location { Id = 1, Name = "Paris" },
                new Location { Id = 2, Name = "London" });

            context.Accommodations.AddRange(
                new Accommodation { Id = 1, Name = "Hilton", Phone = "555-123-4567" },
                new Accommodation { Id = 2, Name = "Marriott", Phone = "555-987-6543" });

            context.Activities.AddRange(
                new Activity { Id = 1, Name = "Sightseeing" },
                new Activity { Id = 2, Name = "Museum Tour" });

            context.SaveChanges();
            return context;
        }

        private static void SetupTempData(Controller controller)
        {
            controller.TempData = new TempDataDictionary(
                new DefaultHttpContext(),
                MockTempDataProvider.Instance);
        }

        [Fact]
        public async Task Index_ShouldReturnAllListsAndMessage()
        {
            using var context = CreateContext(nameof(Index_ShouldReturnAllListsAndMessage));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var result = await controller.Index("Test Message") as ViewResult;
            var model = Assert.IsType<ManageViewModel>(result!.Model);

            Assert.NotEmpty(model.Destinations);
            Assert.NotEmpty(model.Accommodations);
            Assert.NotEmpty(model.Activities);
            Assert.Equal("Test Message", model.Message);
        }

        [Fact]
        public async Task Add_ShouldRejectMultipleEntries()
        {
            using var context = CreateContext(nameof(Add_ShouldRejectMultipleEntries));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel
            {
                NewDestination = "Rome",
                NewActivity = "Wine Tasting"
            };

            var result = await controller.Add(vm);

            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ManageViewModel>(view.Model);
            Assert.Equal("Please only add one item at a time.", model.Message);
        }

        [Fact]
        public async Task Add_ShouldRejectEmptySubmission()
        {
            using var context = CreateContext(nameof(Add_ShouldRejectEmptySubmission));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel();

            var result = await controller.Add(vm);

            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ManageViewModel>(view.Model);
            Assert.Equal("No valid item was entered. Please fill one field.", model.Message);
        }

        [Fact]
        public async Task Add_ShouldAddNewDestination()
        {
            using var context = CreateContext(nameof(Add_ShouldAddNewDestination));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel { NewDestination = "Rome" };

            var result = await controller.Add(vm);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);

            Assert.True(context.Locations.Any(l => l.Name == "Rome"));
            Assert.Equal("Destination 'Rome' added successfully.", controller.TempData["Message"]);
        }

        [Fact]
        public async Task Add_ShouldRejectAccommodationMissingName()
        {
            using var context = CreateContext(nameof(Add_ShouldRejectAccommodationMissingName));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel
            {
                NewAccommodationName = "",
                NewAccommodationPhone = "555-999-8888"
            };

            var result = await controller.Add(vm);
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ManageViewModel>(view.Model);

            Assert.Equal("Accommodation name is required if adding an accommodation.", model.Message);
        }

        [Fact]
        public async Task Add_ShouldRejectInvalidAccommodationPhone()
        {
            using var context = CreateContext(nameof(Add_ShouldRejectInvalidAccommodationPhone));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel
            {
                NewAccommodationName = "Ocean View",
                NewAccommodationPhone = "BADPHONE"
            };

            var result = await controller.Add(vm);
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ManageViewModel>(view.Model);

            Assert.Contains("Please enter a valid phone number", model.Message);
        }

        [Fact]
        public async Task Add_ShouldRejectInvalidAccommodationEmail()
        {
            using var context = CreateContext(nameof(Add_ShouldRejectInvalidAccommodationEmail));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel
            {
                NewAccommodationName = "Lake Cabin",
                NewAccommodationEmail = "not-an-email"
            };

            var result = await controller.Add(vm);
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ManageViewModel>(view.Model);

            Assert.Contains("Please enter a valid email address", model.Message);
        }

        [Fact]
        public async Task Add_ShouldAddNewAccommodation()
        {
            using var context = CreateContext(nameof(Add_ShouldAddNewAccommodation));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel
            {
                NewAccommodationName = "Ocean View",
                NewAccommodationPhone = "555-123-4567",
                NewAccommodationEmail = "stay@ocean.com"
            };

            var result = await controller.Add(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.True(context.Accommodations.Any(a => a.Name == "Ocean View"));
            Assert.Equal("Accommodation 'Ocean View' added successfully.", controller.TempData["Message"]);
        }

        [Fact]
        public async Task Add_ShouldAddNewActivity()
        {
            using var context = CreateContext(nameof(Add_ShouldAddNewActivity));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel { NewActivity = "Skydiving" };

            var result = await controller.Add(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.True(context.Activities.Any(a => a.Name == "Skydiving"));
            Assert.Equal("Activity 'Skydiving' added successfully.", controller.TempData["Message"]);
        }

        [Fact]
        public async Task Delete_ShouldRejectMultipleSelections()
        {
            using var context = CreateContext(nameof(Delete_ShouldRejectMultipleSelections));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel
            {
                DeleteDestinationId = 1,
                DeleteActivityId = 1
            };

            var result = await controller.Delete(vm);
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ManageViewModel>(view.Model);

            Assert.Equal("Please only delete one item at a time.", model.Message);
        }

        [Fact]
        public async Task Delete_ShouldRejectNoSelection()
        {
            using var context = CreateContext(nameof(Delete_ShouldRejectNoSelection));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel();

            var result = await controller.Delete(vm);
            var view = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ManageViewModel>(view.Model);

            Assert.Equal("Please select an item to delete.", model.Message);
        }

        [Fact]
        public async Task Delete_ShouldRemoveDestination()
        {
            using var context = CreateContext(nameof(Delete_ShouldRemoveDestination));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel { DeleteDestinationId = 1 };

            var result = await controller.Delete(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.False(context.Locations.Any(l => l.Id == 1));
            Assert.Contains("deleted", controller.TempData["Message"]!.ToString());
        }

        [Fact]
        public async Task Delete_ShouldRemoveAccommodation()
        {
            using var context = CreateContext(nameof(Delete_ShouldRemoveAccommodation));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel { DeleteAccommodationId = 1 };

            var result = await controller.Delete(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.False(context.Accommodations.Any(a => a.Id == 1));
        }

        [Fact]
        public async Task Delete_ShouldRemoveActivity()
        {
            using var context = CreateContext(nameof(Delete_ShouldRemoveActivity));
            var controller = new ManageController(context);
            SetupTempData(controller);

            var vm = new ManageViewModel { DeleteActivityId = 1 };

            var result = await controller.Delete(vm);
            var redirect = Assert.IsType<RedirectToActionResult>(result);

            Assert.Equal("Index", redirect.ActionName);
            Assert.Equal("Home", redirect.ControllerName);
            Assert.False(context.Activities.Any(a => a.Id == 1));
        }
    }
}
