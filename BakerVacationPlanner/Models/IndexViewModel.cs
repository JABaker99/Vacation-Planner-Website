namespace BakerVacationPlanner.Models
{
    /// <summary>
    /// Represents the data required by the Home/Index view.
    /// Provides paging, sorting, and filtering information for the trip list.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class IndexViewModel
    {
        /// <summary>
        /// The list of trip rows displayed on the current page.
        /// </summary>
        public List<IndexRow> Rows { get; set; } = new();

        /// <summary>
        /// The current page number.
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// The number of trips displayed per page.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// The total number of trips across all pages.
        /// </summary>
        public int TotalRows { get; set; }

        /// <summary>
        /// The total cost of the trips displayed on the current page.
        /// </summary>
        public decimal PageTotal { get; set; }

        /// <summary>
        /// List of available destinations for filtering.
        /// </summary>
        public List<string> Destinations { get; set; } = new();

        /// <summary>
        /// List of available years for filtering.
        /// </summary>
        public List<int> Years { get; set; } = new();

        /// <summary>
        /// The currently selected destination filter value.
        /// </summary>
        public string? FilterDestination { get; set; }

        /// <summary>
        /// The currently selected year filter value.
        /// </summary>
        public int? FilterYear { get; set; }

        /// <summary>
        /// The field currently being used for sorting.
        /// </summary>
        public string SortField { get; set; } = "Destination";

        /// <summary>
        /// The current sorting direction ("asc" or "desc").
        /// </summary>
        public string SortDir { get; set; } = "asc";

        /// <summary>
        /// Calculates the total number of pages based on <see cref="TotalRows"/> and <see cref="PageSize"/>.
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((decimal)TotalRows / PageSize);
    }
}
