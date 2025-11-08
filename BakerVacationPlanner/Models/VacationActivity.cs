namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// Represents the join entity for the many-to-many relationship
    /// between vacations and activities.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class VacationActivity
    {
        /// <summary>
        /// Gets or sets the foreign key for the associated vacation.
        /// </summary>
        public int VacationId { get; set; }

        /// <summary>
        /// Navigation property to the associated vacation.
        /// </summary>
        public Vacation Vacation { get; set; } = null!;

        /// <summary>
        /// Gets or sets the foreign key for the associated activity.
        /// </summary>
        public int ActivityId { get; set; }

        /// <summary>
        /// Navigation property to the associated activity.
        /// </summary>
        public Activity Activity { get; set; } = null!;
    }
}