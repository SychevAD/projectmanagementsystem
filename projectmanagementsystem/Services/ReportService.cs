using ProjectManagementSystem.Data;
using System.Collections.Generic;
using System.Linq;

namespace ProjectManagementSystem.Services;

public class ReportService
{
    private readonly ProjectService _projectService;

    public ReportService(ProjectService projectService)
    {
        _projectService = projectService;
    }

    public object GetProjectReport(int projectId)
    {
        var project = _projectService.GetProject(projectId);
        if (project == null) return new { };

        var tasks = _projectService.GetTasksByProject(projectId);

        return new
        {
            ProjectName = project.Name,
            Progress = project.Progress,
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(t => t.Status == "Завершена"),
            InProgressTasks = tasks.Count(t => t.Status == "В работе"),
            OverdueTasks = tasks.Count(t => t.IsOverdue),
            TasksByStatus = tasks.GroupBy(t => t.Status).ToDictionary(g => g.Key, g => g.Count()),
            Summary = project.Progress >= 90 ? "Проект на финальной стадии" :
                      project.Progress >= 50 ? "Проект выполнен более чем наполовину" :
                      project.Progress > 0 ? "Проект в активной фазе" : "Проект только начат"
        };
    }

    public List<object> GetAllProjectsReports()
    {
        var reports = new List<object>();
        foreach (var project in _projectService.GetAllProjects())
        {
            reports.Add(GetProjectReport(project.Id));
        }
        return reports;
    }
}