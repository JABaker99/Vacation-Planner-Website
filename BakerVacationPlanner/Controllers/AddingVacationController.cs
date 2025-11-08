using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BakerVacationPlanner.Models;

namespace BakerVacationPlanner.Controllers
{
    /// <summary>
    /// Handles the 2-step "Add Vacation" workflow using TempData to pass data
    /// from page to page and only saving to the database on the last step.
    /// Follows the assignment spec: step 1 (general info), step 2 (activities),
    /// Cancel on either step returns to Home/Index with a status message.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class AddingVacationController : Controller
    {
        private readonly VacationPlannerContext _db;

        private const string TempKey = "NewVacationDraft";

        public AddingVacationController(VacationPlannerContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Displays step 1: destination, accommodation, start and end dates.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> AddingVacationDetails()
        {
            var vm = new AddingVacationDetailsViewModel
            {
                Destinations = await _db.Locations
                    .OrderBy(l => l.Name)
                    .Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.Name })
                    .ToListAsync(),
                Accommodations = await _db.Accommodations
                    .OrderBy(a => a.Name)
                    .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name })
                    .ToListAsync()
            };

            var draft = ReadDraftFromTempData(peek: true);
            if (draft != null)
            {
                vm.DestinationId = draft.DestinationId;
                vm.AccommodationId = draft.AccommodationId;
                vm.StartDate = draft.StartDate;
                vm.EndDate = draft.EndDate;
            }

            return View(vm);
        }

        /// <summary>
        /// Receives step 1 ("Next") and stores a draft in TempData. Redirects to step 2.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddingVacationDetails(AddingVacationDetailsViewModel vm)
        {
            await PopulateStep1Lists(vm);

            if (vm.EndDate < vm.StartDate)
                ModelState.AddModelError(nameof(vm.EndDate), "End date must be on/after the start date.");

            if (!ModelState.IsValid)
                return View(vm);

            var draft = new DraftVacation
            {
                DestinationId = vm.DestinationId!.Value,
                AccommodationId = vm.AccommodationId!.Value,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate
            };
            WriteDraftToTempData(draft);

            return RedirectToAction(nameof(AddingThingsToDo));
        }

        /// <summary>
        /// Cancels from step 1 and returns to home with a message.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelFromStep1()
        {
            TempData.Remove(TempKey);
            TempData["Message"] = "Add Vacation canceled on step 1 — nothing was saved.";
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Populates the step1 lists.
        /// </summary>
        /// <param name="vm">The vm.</param>
        private async Task PopulateStep1Lists(AddingVacationDetailsViewModel vm)
        {
            vm.Destinations = await _db.Locations
                .OrderBy(l => l.Name)
                .Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.Name })
                .ToListAsync();

            vm.Accommodations = await _db.Accommodations
                .OrderBy(a => a.Name)
                .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name })
                .ToListAsync();
        }

        /// <summary>
        /// Displays step 2: multi-select list of activities; heading includes destination name.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> AddingThingsToDo()
        {
            var draft = ReadDraftFromTempData(peek: true);
            if (draft == null)
            {
                TempData["Message"] = "Your draft was not found. Please start again.";
                return RedirectToAction(nameof(AddingVacationDetails));
            }

            var destinationName = await _db.Locations
                .Where(l => l.Id == draft.DestinationId)
                .Select(l => l.Name)
                .FirstOrDefaultAsync() ?? "Destination";

            var vm = new AddingThingsToDoViewModel
            {
                DestinationName = destinationName,
                Activities = await _db.Activities
                    .OrderBy(a => a.Name)
                    .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name })
                    .ToListAsync()
            };

            return View(vm);
        }

        /// <summary>
        /// Saves the vacation and selected activities to the database. Clears TempData on success.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFinal(AddingThingsToDoViewModel vm)
        {
            var draft = ReadDraftFromTempData(peek: false);
            if (draft == null)
            {
                TempData["Message"] = "Your draft was not found. Please start again.";
                return RedirectToAction(nameof(AddingVacationDetails));
            }

            var vacation = new Vacation
            {
                LocationId = draft.DestinationId,
                AccommodationId = draft.AccommodationId,
                StartDate = draft.StartDate,
                EndDate = draft.EndDate,
                VacationActivities = new List<VacationActivity>()
            };

            if (vm.SelectedActivityIds != null && vm.SelectedActivityIds.Count > 0)
            {
                foreach (var id in vm.SelectedActivityIds.Distinct())
                    vacation.VacationActivities.Add(new VacationActivity { ActivityId = id });
            }

            _db.Vacations.Add(vacation);
            await _db.SaveChangesAsync();

            TempData["Message"] = "Vacation saved successfully.";
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Cancels from step2.
        /// </summary>
        /// <returns>to Home page</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelFromStep2()
        {
            TempData.Remove(TempKey);
            TempData["Message"] = "Add Vacation canceled on step 2 — nothing was saved.";
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Reads the draft from temporary data.
        /// </summary>
        /// <param name="peek">if set to <c>true</c> [peek].</param>
        /// <returns>The draft vacation to be submitted as a vacation</returns>
        private DraftVacation? ReadDraftFromTempData(bool peek)
        {
            if (!TempData.ContainsKey(TempKey))
                return null;

            var json = peek ? (string?)TempData.Peek(TempKey) : (string?)TempData[TempKey];
            if (string.IsNullOrWhiteSpace(json)) return null;

            return JsonSerializer.Deserialize<DraftVacation>(json);
        }

        /// <summary>
        /// Writes the draft to temporary data.
        /// </summary>
        /// <param name="draft">The draft.</param>
        private void WriteDraftToTempData(DraftVacation draft)
        {
            TempData[TempKey] = JsonSerializer.Serialize(draft);
        }

        /// <summary>
        /// This is used to help with the temp drafting of a vaction between steps.
        /// </summary>
        private sealed class DraftVacation
        {
            /// <summary>
            /// Gets or sets the destination identifier.
            /// </summary>
            /// <value>
            /// The destination identifier.
            /// </value>
            public int DestinationId { get; set; }

            /// <summary>
            /// Gets or sets the accommodation identifier.
            /// </summary>
            /// <value>
            /// The accommodation identifier.
            /// </value>
            public int AccommodationId { get; set; }

            /// <summary>
            /// Gets or sets the start date.
            /// </summary>
            /// <value>
            /// The start date.
            /// </value>
            public DateTime StartDate { get; set; }

            /// <summary>
            /// Gets or sets the end date.
            /// </summary>
            /// <value>
            /// The end date.
            /// </value>
            public DateTime EndDate { get; set; }
        }
    }
}
