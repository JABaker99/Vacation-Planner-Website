using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// ViewModel used for Step 1 of the Add-Vacation process.
    /// Collects basic vacation details such as destination,
    /// accommodation, and start/end dates.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class AddingVacationDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the selected destination.
        /// </summary>
        /// <value>
        /// The unique identifier of the chosen <see cref="Location"/>.
        /// </value>
        [Display(Name = "Destination")]
        [Required]
        public int? DestinationId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the selected accommodation.
        /// </summary>
        /// <value>
        /// The unique identifier of the chosen <see cref="Accommodation"/>.
        /// </value>
        [Display(Name = "Accommodation")]
        [Required]
        public int? AccommodationId { get; set; }

        /// <summary>
        /// Gets or sets the starting date for the vacation.
        /// </summary>
        /// <value>
        /// The date on which the vacation begins.
        /// </value>
        [Display(Name = "Starting Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime StartDate { get; set; } = DateTime.Today;

        /// <summary>
        /// Gets or sets the ending date for the vacation.
        /// </summary>
        /// <value>
        /// The date on which the vacation ends.
        /// </value>
        [Display(Name = "Ending Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime EndDate { get; set; } = DateTime.Today;

        /// <summary>
        /// Gets or sets the list of all available destinations
        /// displayed in the destination drop-down list.
        /// </summary>
        /// <value>
        /// A collection destinations.
        /// </value>
        public List<SelectListItem> Destinations { get; set; } = new();

        /// <summary>
        /// Gets or sets the list of accommodations.
        /// </summary>
        /// <value>
        /// The accommodations.
        /// </value>
        public List<SelectListItem> Accommodations { get; set; } = new();
    }
}
