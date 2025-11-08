using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// Represents a travel destination or location where a vacation can take place.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class Location
    {
        /// <summary>
        /// Gets or sets the unique identifier for the location.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the destination or location.
        /// </summary>
        [Required(ErrorMessage = "Location name is required.")]
        [StringLength(200, ErrorMessage = "Location name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property representing all vacations at this location.
        /// </summary>
        public ICollection<Vacation> Vacations { get; set; } = new List<Vacation>();
    }
}