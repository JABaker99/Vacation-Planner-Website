using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BakerVacationPlanner.Models;

namespace BakerVacationPlanner.Controllers
{
    /// <summary>
    /// Handles adding and deleting destinations, accommodations, and activities.
    /// Includes validation for user input, TempData-based feedback messages,
    /// and page refresh logic for handling both success and error scenarios.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class ManageController : Controller
    {
        /// <summary>
        /// The database context
        /// </summary>
        private readonly VacationPlannerContext _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManageController"/> class.
        /// </summary>
        /// <param name="db">The EF Core database context used to access planner data.</param>
        public ManageController(VacationPlannerContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Displays the management page for destinations, accommodations, and activities.
        /// Populates all dropdown lists and optionally shows a message if provided.
        /// </summary>
        /// <param name="message">An optional message to display on the page.</param>
        /// <returns>The Manage Index view with a populated <see cref="ManageViewModel"/>.</returns>
        [HttpGet]
        public async Task<IActionResult> Index(string? message = null)
        {
            var vm = new ManageViewModel
            {
                Destinations = await _db.Locations.OrderBy(l => l.Name).ToListAsync(),
                Accommodations = await _db.Accommodations.OrderBy(a => a.Name).ToListAsync(),
                Activities = await _db.Activities.OrderBy(a => a.Name).ToListAsync(),
                Message = message
            };

            return View(vm);
        }

        /// <summary>
        /// Handles adding a new destination, accommodation, or activity.
        /// Validates the user input to ensure only one section is filled at a time.
        /// Returns to the home page on success or reloads the page on validation failure.
        /// </summary>
        /// <param name="vm">The view model containing the new item data.</param>
        /// <returns>The Manage Index view on validation error; redirects to Home/Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ManageViewModel vm)
        {
            int itemsEntered = 0;

            bool destinationEntered = !string.IsNullOrWhiteSpace(vm.NewDestination);
            bool accommodationEntered =
                !string.IsNullOrWhiteSpace(vm.NewAccommodationName) ||
                !string.IsNullOrWhiteSpace(vm.NewAccommodationPhone) ||
                !string.IsNullOrWhiteSpace(vm.NewAccommodationEmail);
            bool acctivityEntered = !string.IsNullOrWhiteSpace(vm.NewActivity);

            itemsEntered = (destinationEntered ? 1 : 0) + (accommodationEntered ? 1 : 0) + (acctivityEntered ? 1 : 0);

            if (itemsEntered > 1)
            {
                vm.Message = "Please only add one item at a time.";
                await ReloadLists(vm);
                return View("Index", vm);
            }

            if (itemsEntered == 0)
            {
                vm.Message = "No valid item was entered. Please fill one field.";
                await ReloadLists(vm);
                return View("Index", vm);
            }

            if (destinationEntered)
            {
                _db.Locations.Add(new Location { Name = vm.NewDestination!.Trim() });
                await _db.SaveChangesAsync();
                TempData["Message"] = $"Destination '{vm.NewDestination}' added successfully.";
                return RedirectToAction("Index", "Home");
            }

            if (accommodationEntered)
            {
                bool hasName = !string.IsNullOrWhiteSpace(vm.NewAccommodationName);
                bool hasPhone = !string.IsNullOrWhiteSpace(vm.NewAccommodationPhone);
                bool hasEmail = !string.IsNullOrWhiteSpace(vm.NewAccommodationEmail);

                if (!hasName && (hasPhone || hasEmail))
                {
                    vm.Message = "Accommodation name is required if adding an accommodation.";
                    await ReloadLists(vm);
                    return View("Index", vm);
                }

                if (hasPhone && !System.Text.RegularExpressions.Regex.IsMatch(vm.NewAccommodationPhone!,
                        @"^(\+?\d{1,3}[- ]?)?\(?\d{3}\)?[- ]?\d{3}[- ]?\d{4}$"))
                {
                    vm.Message = "Please enter a valid phone number (e.g., 555-123-4567 or +1-555-123-4567).";
                    await ReloadLists(vm);
                    return View("Index", vm);
                }

                if (hasEmail && !new EmailAddressAttribute().IsValid(vm.NewAccommodationEmail))
                {
                    vm.Message = "Please enter a valid email address (e.g., name@example.com).";
                    await ReloadLists(vm);
                    return View("Index", vm);
                }

                if (hasName)
                {
                    _db.Accommodations.Add(new Accommodation
                    {
                        Name = vm.NewAccommodationName!.Trim(),
                        Phone = vm.NewAccommodationPhone,
                        Email = vm.NewAccommodationEmail
                    });

                    await _db.SaveChangesAsync();
                    TempData["Message"] = $"Accommodation '{vm.NewAccommodationName}' added successfully.";
                    return RedirectToAction("Index", "Home");
                }

                vm.Message = "Please enter an accommodation name (phone and email optional).";
                await ReloadLists(vm);
                return View("Index", vm);
            }

            if (acctivityEntered)
            {
                _db.Activities.Add(new Activity { Name = vm.NewActivity!.Trim() });
                await _db.SaveChangesAsync();
                TempData["Message"] = $"Activity '{vm.NewActivity}' added successfully.";
                return RedirectToAction("Index", "Home");
            }

            vm.Message = "Unknown add condition encountered.";
            await ReloadLists(vm);
            return View("Index", vm);
        }

        /// <summary>
        /// Handles deletion of a destination, accommodation, or activity.
        /// Ensures only one item is selected at a time and displays an error if multiple or none are chosen.
        /// Returns to Home/Index with a success message when deletion is successful.
        /// </summary>
        /// <param name="vm">The view model containing the selected items for deletion.</param>
        /// <returns>The Manage Index view on validation error; redirects to Home/Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(ManageViewModel vm)
        {
            int itemsToDelete = 0;

            if (vm.DeleteDestinationId.HasValue)
            {
                var dest = await _db.Locations.FindAsync(vm.DeleteDestinationId);
                if (dest != null)
                {
                    _db.Locations.Remove(dest);
                    itemsToDelete++;
                    TempData["Message"] = $"Destination '{dest.Name}' deleted.";
                }
            }

            if (vm.DeleteAccommodationId.HasValue)
            {
                var acc = await _db.Accommodations.FindAsync(vm.DeleteAccommodationId);
                if (acc != null)
                {
                    _db.Accommodations.Remove(acc);
                    itemsToDelete++;
                    TempData["Message"] = $"Accommodation '{acc.Name}' deleted.";
                }
            }

            if (vm.DeleteActivityId.HasValue)
            {
                var act = await _db.Activities.FindAsync(vm.DeleteActivityId);
                if (act != null)
                {
                    _db.Activities.Remove(act);
                    itemsToDelete++;
                    TempData["Message"] = $"Activity '{act.Name}' deleted.";
                }
            }

            if (itemsToDelete > 1)
            {
                vm.Message = "Please only delete one item at a time.";
                await ReloadLists(vm);
                vm.DeleteDestinationId = null;
                vm.DeleteAccommodationId = null;
                vm.DeleteActivityId = null;

                ModelState.Clear();
                return View("Index", vm);
            }

            if (itemsToDelete == 0)
            {
                vm.Message = "Please select an item to delete.";
                await ReloadLists(vm);
                return View("Index", vm);
            }

            try
            {
                await _db.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            catch (DbUpdateException)
            {
                vm.Message = "Unable to delete item — it is currently used in an existing vacation.";
                await ReloadLists(vm);
                vm.DeleteDestinationId = null;
                vm.DeleteAccommodationId = null;
                vm.DeleteActivityId = null;

                ModelState.Clear();
                return View("Index", vm);
            }
        }

        /// <summary>
        /// Reloads the lists of destinations, accommodations, and activities
        /// for the <see cref="ManageViewModel"/> when re-rendering the view.
        /// </summary>
        /// <param name="vm">The view model whose lists should be repopulated.</param>
        private async Task ReloadLists(ManageViewModel vm)
        {
            vm.Destinations = await _db.Locations.OrderBy(l => l.Name).ToListAsync();
            vm.Accommodations = await _db.Accommodations.OrderBy(a => a.Name).ToListAsync();
            vm.Activities = await _db.Activities.OrderBy(a => a.Name).ToListAsync();
        }
    }
}
