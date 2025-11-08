using System;
using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="IndexRow"/> model class.
    /// Ensures default initialization and property behavior are correct
    /// for display of vacation summary data.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class IndexRowTests
    {
        [Fact]
        public void IndexRow_DefaultConstructor_ShouldInitializeEmptyStrings()
        {
            var row = new IndexRow();

            Assert.Equal(string.Empty, row.Destination);
            Assert.Equal(string.Empty, row.Accommodation);
            Assert.Equal(string.Empty, row.ThingsToDo);
        }

        [Fact]
        public void IndexRow_ShouldAllowSettingAndGettingAllProperties()
        {
            var start = new DateTime(2025, 6, 1);
            var end = new DateTime(2025, 6, 10);

            var row = new IndexRow
            {
                VacationId = 101,
                Destination = "Hawaii",
                StartDate = start,
                EndDate = end,
                Accommodation = "Ocean View Resort",
                ThingsToDo = "Surfing, Hiking, Luaus"
            };

            Assert.Equal(101, row.VacationId);
            Assert.Equal("Hawaii", row.Destination);
            Assert.Equal(start, row.StartDate);
            Assert.Equal(end, row.EndDate);
            Assert.Equal("Ocean View Resort", row.Accommodation);
            Assert.Equal("Surfing, Hiking, Luaus", row.ThingsToDo);
        }

        [Fact]
        public void IndexRow_StartAndEndDates_ShouldBeValidDateTimeValues()
        {
            var row = new IndexRow();

            row.StartDate = new DateTime(2025, 1, 1);
            row.EndDate = new DateTime(2025, 1, 10);

            Assert.True(row.EndDate > row.StartDate);
            Assert.Equal(new DateTime(2025, 1, 1), row.StartDate);
            Assert.Equal(new DateTime(2025, 1, 10), row.EndDate);
        }

        [Fact]
        public void IndexRow_ThingsToDo_ShouldAllowCommaSeparatedActivities()
        {
            var row = new IndexRow
            {
                ThingsToDo = "Museum, Beach, Shopping"
            };

            var activities = row.ThingsToDo.Split(", ");

            Assert.Equal(3, activities.Length);
            Assert.Contains("Museum", activities);
            Assert.Contains("Beach", activities);
            Assert.Contains("Shopping", activities);
        }
    }
}
