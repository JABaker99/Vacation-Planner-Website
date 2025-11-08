using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="VacationActivity"/> join entity.
    /// Confirms that property assignments and navigation relationships behave correctly.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class VacationActivityTests
    {

        [Fact]
        public void VacationActivity_ShouldStoreAndReturnForeignKeys()
        {
            var va = new VacationActivity
            {
                VacationId = 10,
                ActivityId = 20
            };

            Assert.Equal(10, va.VacationId);
            Assert.Equal(20, va.ActivityId);
        }

        [Fact]
        public void VacationActivity_ShouldAllowSettingVacationNavigationProperty()
        {
            var vacation = new Vacation { Id = 5 };
            var va = new VacationActivity();

            va.Vacation = vacation;

            Assert.Equal(5, va.Vacation.Id);
            Assert.Same(vacation, va.Vacation);
        }

        [Fact]
        public void VacationActivity_ShouldAllowSettingActivityNavigationProperty()
        {
            var activity = new Activity { Id = 7, Name = "Kayaking" };
            var va = new VacationActivity();

            va.Activity = activity;

            Assert.Equal(7, va.Activity.Id);
            Assert.Equal("Kayaking", va.Activity.Name);
            Assert.Same(activity, va.Activity);
        }
    }
}
