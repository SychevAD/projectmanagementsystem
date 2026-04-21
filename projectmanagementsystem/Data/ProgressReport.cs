namespace ProjectManagementSystem.Data;

public class ProgressReport
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public DateTime ReportDate { get; set; } = DateTime.Now;
    public double OverallProgress { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int OverdueTasks { get; set; }
    public Dictionary<string, int> TasksByStatus { get; set; } = new();
    public Dictionary<string, int> TasksByPriority { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
    public List<string> KeyAchievements { get; set; } = new();
    public List<string> Blockers { get; set; } = new();
    public List<string> NextSteps { get; set; } = new();
}