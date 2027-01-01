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

        [Fact]
        public void FilterTasks_WhenTasksIsNull()
        {
            var sevice = new TaskService();
            Assert.Throws<ArgumentNullException>(() => service.FilterTasks(null!, "bug?"));
        }

        [Fact]
        public void FilterTasks_Returns_Correct_Value()
        {
            var service = new TaskService();
            var tasks = new List<string> {"Fix login bug", "Add tests", "BUG in payment" };
            var result = service.FilterTasks(tasks, "bug");
            Assert.Equal(new List<string> {"Fix login bug", "BUG in payment" }, result);
        }

        [Theory]
        [InlineData("Fix login bug", "[Priority: High] Task: Fix login bug (Active)")]
        [InlineData("Deploy app", "[Priority: High] Task: Deploy app (Active)")]
        public void FormatTaskSummory_Returns_Correct_Value(string title, string expected)
        {
            var service = new TaskService();
            var result = service.FormatTaskSummary(title);
            Assert.Equal(expected, result);
        }
    }
}
