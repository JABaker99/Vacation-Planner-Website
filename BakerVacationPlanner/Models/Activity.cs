using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// Represents an activity that can be part of a vacation
    /// (for example, a tour, hike, museum visit, or wine tasting).
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class Activity
    {
        /// <summary>
        /// Gets or sets the unique identifier for the activity.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the descriptive name of the activity.
        /// </summary>
        [Required(ErrorMessage = "Activity name is required.")]
        [StringLength(200, ErrorMessage = "Activity name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property representing all vacations that include this activity.
        /// </summary>
        public ICollection<VacationActivity> VacationActivities { get; set; } = new List<VacationActivity>();
    }
}