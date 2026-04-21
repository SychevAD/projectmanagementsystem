namespace ProjectManagementSystem.Data;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public int AssignedToId { get; set; }
    public string Status { get; set; } = "Новая";
    public string Priority { get; set; } = "Средний";
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }

    public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.Now && Status != "Завершена";
}