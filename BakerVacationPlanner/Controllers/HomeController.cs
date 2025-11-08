using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BakerVacationPlanner.Models;

namespace BakerVacationPlanner.Controllers
{
    /// <summary>
    /// Handles requests for displaying, filtering, sorting, and paging vacation data.
    /// Implements the Murach ASP.NET MVC pattern for entity management.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// The database context
        /// </summary>
        private readonly VacationPlannerContext _context;

        /// <summary>
        /// Initializes the HomeController with the application's database context.
        /// </summary>
        /// <param name="db">The injected EF Core database context.</param>
        public HomeController(VacationPlannerContext db)
        {
            _context = db;
        }

        /// <summary>
        /// Displays the vacation list page with optional filtering, sorting, and pagination.
        /// </summary>
        /// <param name="page">The current page number (default is 1).</param>
        /// <param name="pageSize">The number of vacations per page (default is 4).</param>
        /// <param name="sortField">The column name used for sorting (default is "Destination").</param>
        /// <param name="sortDir">The direction of sorting ("asc" or "desc").</param>
        /// <param name="Destination">Optional filter for destination name.</param>
        /// <param name="Year">Optional filter for vacation start year.</param>
        /// <returns>The Index view with a populated <see cref="IndexViewModel"/>.</returns>
        public async Task<IActionResult> Index(
            int page = 1,
            int pageSize = 4,
            string sortField = "Destination",
            string sortDir = "asc",
            string? Destination = null,
            int? Year = null)
        {
            pageSize = Math.Clamp(pageSize, 1, 20);

            var query = _context.Vacations
                .Include(v => v.Location)
                .Include(v => v.Accommodation)
                .Include(v => v.VacationActivities)
                    .ThenInclude(va => va.Activity)
                .AsQueryable();

            if (!string.IsNullOrEmpty(Destination))
                query = query.Where(v => v.Location!.Name.Contains(Destination));

            if (Year.HasValue)
                query = query.Where(v => v.StartDate.Year == Year.Value);

            var total = await query.CountAsync();

            query = (sortField, sortDir.ToLower()) switch
            {
                ("Destination", "asc") => query.OrderBy(v => v.Location!.Name),
                ("Destination", "desc") => query.OrderByDescending(v => v.Location!.Name),

                ("StartDate", "asc") => query.OrderBy(v => v.StartDate),
                ("StartDate", "desc") => query.OrderByDescending(v => v.StartDate),

                ("EndDate", "asc") => query.OrderBy(v => v.EndDate),
                ("EndDate", "desc") => query.OrderByDescending(v => v.EndDate),

                ("Accommodation", "asc") => query.OrderBy(v => v.Accommodation!.Name),
                ("Accommodation", "desc") => query.OrderByDescending(v => v.Accommodation!.Name),

                ("ThingsToDo", "asc") => query.OrderBy(v => v.VacationActivities.FirstOrDefault()!.Activity!.Name),
                ("ThingsToDo", "desc") => query.OrderByDescending(v => v.VacationActivities.FirstOrDefault()!.Activity!.Name),

                _ => query.OrderBy(v => v.Location!.Name)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new IndexViewModel
            {
                Rows = items.Select(i => new IndexRow
                {
                    VacationId = i.Id,
                    Destination = i.Location?.Name ?? "Unknown",
                    StartDate = i.StartDate,
                    EndDate = i.EndDate,
                    Accommodation = i.Accommodation?.Name ?? "None",
                    ThingsToDo = string.Join(", ", i.VacationActivities.Select(va => va.Activity!.Name))
                }).ToList(),

                Page = page,
                PageSize = pageSize,
                TotalRows = total,

                Destinations = await _context.Locations
                    .Select(l => l.Name)
                    .Distinct()
                    .OrderBy(d => d)
                    .ToListAsync(),

                Years = await _context.Vacations
                    .Select(v => v.StartDate.Year)
                    .Distinct()
                    .OrderBy(y => y)
                    .ToListAsync(),

                FilterDestination = Destination,
                FilterYear = Year,
                SortField = sortField,
                SortDir = sortDir
            };

            return View(vm);
        }

        /// <summary>
        /// Deletes a vacation by its ID. If successful, redirects to the home page
        /// with a success message displayed in TempData.
        /// </summary>
        /// <param name="id">The unique identifier of the vacation to delete.</param>
        /// <returns>Redirects to Index with a TempData message.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVacation(int id)
        {
            var vacation = await _context.Vacations
                .Include(v => v.VacationActivities)
                .Include(v => v.Location)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vacation == null)
            {
                TempData["Message"] = "The selected vacation could not be found.";
                return RedirectToAction("Index");
            }

            try
            {
                var locationName = vacation.Location?.Name ?? "Unknown";

                _context.VacationActivities.RemoveRange(vacation.VacationActivities);
                _context.Vacations.Remove(vacation);
                await _context.SaveChangesAsync();

                TempData["Message"] = $"Vacation to '{locationName}' deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["Message"] = "Unable to delete the selected vacation because it is referenced by other data.";
            }

            return RedirectToAction("Index");
        }

    }
}
