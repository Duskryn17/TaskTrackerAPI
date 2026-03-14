namespace TaskTrackerAPI.Models;

public class BugReportTask : BaseTask
{
    public string SeverityLevel { get; set; } = "Low"; // "High", "Medium", "Low"
}