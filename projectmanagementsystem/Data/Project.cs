namespace ProjectManagementSystem.Data;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Активный";
    public List<int> TaskIds { get; set; } = new();
    public int CompletedTasks { get; set; }

    public double Progress => TaskIds.Count > 0 ? (CompletedTasks * 100.0 / TaskIds.Count) : 0;
}