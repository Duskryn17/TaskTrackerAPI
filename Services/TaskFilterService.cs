using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Services;

public static class TaskFilterService
{
    public static IEnumerable<BugReportTask> GetHighPriorityBugs(IEnumerable<BaseTask> tasks) =>
        tasks.OfType<BugReportTask>()
             .Where(t => !t.IsCompleted && t.SeverityLevel == "High")
             .OrderByDescending(t => t.CreatedAt);

    public static double GetTotalFeatureHours(IEnumerable<BaseTask> tasks) =>
        tasks.OfType<FeatureRequestTask>()
             .Where(t => !t.IsCompleted)
             .Sum(t => t.EstimatedHours);
}