using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskTracker
{
    public class TaskService
    {
        // Bug: Should calculate discount as price / 10 but returns price * 10
        public int CalculateDiscount(int price)
        {
            return price / 10; // ❌ Buggy implementation
        }

        // Bug: Title must be at least 5 chars, but uses >5
        public bool ValidateTaskTitle(string title)
        {
            return title.Length >= 5; // ❌ Buggy implementation
        }

        // Base method for Step 5 conflict
        public string FormatTaskSummary(string title)
        {
            return $"[Priority: High] Task: {title} (Active)";
        }

        public string GetTaskStatus(string title) =>
            title?.Contains("done", StringComparison.OrdinalIgnoreCase) == true
                ? "Completed"
                : "Pending";

        public List<string> FilterTasks(IEnumerable<string> tasks, string keyword)
        {
            ArgumentNullException.ThrowIfNull(tasks);
            return [.. tasks.Where(task => task?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true)];
        }
    }
}
