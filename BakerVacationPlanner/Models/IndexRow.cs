namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// Represents a single vacation row displayed on the homepage list.
    /// Contains summary information about each vacation for the Index view.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class IndexRow
    {
        /// <summary>
        /// Unique identifier for the vacation.
        /// </summary>
        public int VacationId { get; set; }

        /// <summary>
        /// The destination or location name for the vacation.
        /// </summary>
        public string Destination { get; set; } = string.Empty;

        /// <summary>
        /// The date the vacation begins.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// The date the vacation ends.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// The name of the accommodation (e.g., hotel, resort, cabin).
        /// </summary>
        public string Accommodation { get; set; } = string.Empty;

        /// <summary>
        /// A comma-separated list of activities or things to do for the vacation.
        /// </summary>
        public string ThingsToDo { get; set; } = string.Empty;
    }
}