using BakerVacationPlanner.Models;
using Xunit;

namespace BakersVacationPlannerTest
{
    /// <summary>
    /// Unit tests for the <see cref="ErrorViewModel"/> class.
    /// Ensures that error handling properties behave as expected.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class ErrorViewModelTests
    {
        [Fact]
        public void ErrorViewModel_DefaultConstructor_ShouldHaveNullRequestId()
        {
            var model = new ErrorViewModel();

            Assert.Null(model.RequestId);
            Assert.False(model.ShowRequestId);
        }

        [Fact]
        public void ErrorViewModel_ShouldReturnTrue_WhenRequestIdIsSet()
        {
            var model = new ErrorViewModel
            {
                RequestId = "12345-ABC"
            };

            Assert.True(model.ShowRequestId);
            Assert.Equal("12345-ABC", model.RequestId);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void ErrorViewModel_ShouldReturnFalse_ForNullOrEmptyRequestId(string? requestId)
        {
            var model = new ErrorViewModel { RequestId = requestId };

            Assert.False(model.ShowRequestId);
        }

        [Fact]
        public void ErrorViewModel_ShouldReturnTrue_ForWhitespaceRequestId()
        {
            var model = new ErrorViewModel { RequestId = " " };

            Assert.True(model.ShowRequestId);
        }


        [Fact]
        public void ErrorViewModel_ShouldReturnTrue_ForNonEmptyRequestId()
        {
            var model = new ErrorViewModel
            {
                RequestId = "REQ-001"
            };

            var result = model.ShowRequestId;

            Assert.True(result);
        }
    }
}