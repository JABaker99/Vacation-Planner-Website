using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// ViewModel used for Step 2 of the Add-Vacation process.
    /// Contains the destination name, a selectable list of activities,
    /// and the IDs of activities chosen by the user.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class AddingThingsToDoViewModel
    {
        /// <summary>
        /// Gets or sets the name of the destination displayed
        /// in the page heading for reference.
        /// </summary>
        /// <value>
        /// The name of the selected destination.
        /// </value>
        public string DestinationName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the IDs of the activities selected by the user.
        /// Multiple values may be chosen using CTRL (or CMD on Mac).
        /// </summary>
        /// <value>
        /// A list of activity IDs chosen for the new vacation.
        /// </value>
        [Display(Name = "Activities (hold CTRL to multi-select)")]
        public List<int> SelectedActivityIds { get; set; } = new();

        /// <summary>
        /// Gets or sets the list of all available activities
        /// rendered in the multi-select control.
        /// </summary>
        /// <value>
        /// A list of <see cref="SelectListItem"/> objects representing activities.
        /// </value>
        public List<SelectListItem> Activities { get; set; } = new();
    }
}
