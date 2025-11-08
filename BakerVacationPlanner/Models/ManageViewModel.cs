using System.Collections.Generic;

namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// ViewModel used by the Manage page to handle adding and deleting
    /// destinations, accommodations, and activities. Provides both user input
    /// fields and lists for dropdown data binding.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class ManageViewModel
    {
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string? Message { get; set; }

        /// <summary>
        /// Creates new destination.
        /// </summary>
        /// <value>
        /// The new destination.
        /// </value>
        public string? NewDestination { get; set; }

        /// <summary>
        /// Creates new accommodationname.
        /// </summary>
        /// <value>
        /// The new name of the accommodation.
        /// </value>
        public string? NewAccommodationName { get; set; }

        /// <summary>
        /// Creates new accommodationphone.
        /// </summary>
        /// <value>
        /// The new accommodation phone.
        /// </value>
        public string? NewAccommodationPhone { get; set; }

        /// <summary>
        /// Creates new accommodationemail.
        /// </summary>
        /// <value>
        /// The new accommodation email.
        /// </value>
        public string? NewAccommodationEmail { get; set; }

        /// <summary>
        /// Creates new activity.
        /// </summary>
        /// <value>
        /// The new activity.
        /// </value>
        public string? NewActivity { get; set; }

        /// <summary>
        /// Gets or sets the delete destination identifier.
        /// </summary>
        /// <value>
        /// The delete destination identifier.
        /// </value>
        public int? DeleteDestinationId { get; set; }

        /// <summary>
        /// Gets or sets the delete accommodation identifier.
        /// </summary>
        /// <value>
        /// The delete accommodation identifier.
        /// </value>
        public int? DeleteAccommodationId { get; set; }

        /// <summary>
        /// Gets or sets the delete activity identifier.
        /// </summary>
        /// <value>
        /// The delete activity identifier.
        /// </value>
        public int? DeleteActivityId { get; set; }

        /// <summary>
        /// Gets or sets the list of destinations.
        /// </summary>
        /// <value>
        /// The list of destinations.
        /// </value>
        public List<Location> Destinations { get; set; } = new();

        /// <summary>
        /// Gets or sets the list of accommodations.
        /// </summary>
        /// <value>
        /// The list of accommodations.
        /// </value>
        public List<Accommodation> Accommodations { get; set; } = new();

        /// <summary>
        /// Gets or sets the list of activities.
        /// </summary>
        /// <value>
        /// The list of activities.
        /// </value>
        public List<Activity> Activities { get; set; } = new();
    }
}