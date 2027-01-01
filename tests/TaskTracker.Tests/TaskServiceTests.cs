using Xunit;
using TaskTracker;

namespace TaskTracker.Tests
{
    public class TaskServiceTests
    {
        [Theory]
        [InlineData(100, 10)]
        [InlineData(0, 0)]
        public void CalculateDiscount_Returns_Correct_Value(int price, int expected)
        {
            var service = new TaskService();
            var result = service.CalculateDiscount(price);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("12345", true)]
        [InlineData("1234", false)]
        public void ValidateTaskTitle_Returns_Correct_Value(string title, bool expected)
        {
            var service = new TaskService();
            var result = service.ValidateTaskTitle(title);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("Task is Done", "Completed")]
        [InlineData("done", "Completed")]
        [InlineData("DONE", "Completed")]
        [InlineData("In progress", "Pending")]
        public void GetTaskStatus_Returns_Correct_Value(string title, string expected)
        {
            var service = new TaskService();
            var result = service.GetTaskStatus(title);
            Assert.Equal(expected, result);
        }
    }
}
