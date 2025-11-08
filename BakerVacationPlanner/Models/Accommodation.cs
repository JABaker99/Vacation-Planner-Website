using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// Represents an accommodation option (hotel, B&B, etc.).
    /// Includes validation to ensure phone numbers are properly formatted
    /// and that the accommodation name and phone are required.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class Accommodation
    {
        /// <summary>
        /// Gets or sets the unique identifier for the accommodation.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the accommodation.
        /// </summary>
        [Required(ErrorMessage = "Accommodation name is required.")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the phone number for the accommodation.
        /// This field is required and must be a valid phone number format.
        /// </summary>
        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(50, ErrorMessage = "Phone number cannot exceed 50 characters.")]
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address for the accommodation (optional).
        /// Must be a valid email format if provided.
        /// </summary>
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters.")]
        public string? Email { get; set; }

        /// <summary>
        /// Navigation property for vacations that use this accommodation.
        /// </summary>
        public ICollection<Vacation> Vacations { get; set; } = new List<Vacation>();
    }
}
