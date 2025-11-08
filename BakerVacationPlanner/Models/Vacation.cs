using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// Represents a planned vacation including its location, dates,
    /// selected accommodation, and associated activities.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class Vacation
    {
        /// <summary>
        /// Gets or sets the unique identifier for the vacation.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the foreign key for the associated location.
        /// </summary>
        [Required]
        public int LocationId { get; set; }

        /// <summary>
        /// Navigation property to the vacation's destination location.
        /// </summary>
        public Location Location { get; set; } = null!;

        /// <summary>
        /// Gets or sets the optional foreign key for the accommodation.
        /// </summary>
        public int? AccommodationId { get; set; }

        /// <summary>
        /// Navigation property to the accommodation where the vacation takes place.
        /// </summary>
        public Accommodation? Accommodation { get; set; }

        /// <summary>
        /// Gets or sets the start date of the vacation.
        /// </summary>
        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date of the vacation.
        /// </summary>
        [Required(ErrorMessage = "End date is required.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Navigation property representing all activities associated with this vacation.
        /// </summary>
        public ICollection<VacationActivity> VacationActivities { get; set; } = new List<VacationActivity>();
    }
}
