using ProjectManagementSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectManagementSystem.Services;

public class ProjectService
{
    private List<Project> _projects = new();
    private List<TaskItem> _tasks = new();
    private List<TeamMember> _members = new();

    public ProjectService()
    {
        InitializeData();
    }

    private void InitializeData()
    {
        _members = new List<TeamMember>
        {
            new() { Id = 1, Name = "Иван Петров", Email = "ivan@company.ru", Role = "Руководитель" },
            new() { Id = 2, Name = "Анна Сидорова", Email = "anna@company.ru", Role = "Разработчик" },
            new() { Id = 3, Name = "Сергей Иванов", Email = "sergey@company.ru", Role = "Тестировщик" }
        };

        _projects = new List<Project>
        {
            new() { Id = 1, Name = "Корпоративный сайт", Description = "Разработка сайта",
                    StartDate = DateTime.Now.AddMonths(-1), EndDate = DateTime.Now.AddMonths(1) },
            new() { Id = 2, Name = "Мобильное приложение", Description = "Разработка приложения",
                    StartDate = DateTime.Now.AddDays(-15), EndDate = DateTime.Now.AddMonths(2) }
        };

        _tasks = new List<TaskItem>
        {
            new() { Id = 1, Title = "Дизайн главной страницы", ProjectId = 1, AssignedToId = 2,
                    Status = "Завершена", DueDate = DateTime.Now.AddDays(-5), CompletedDate = DateTime.Now.AddDays(-6) },
            new() { Id = 2, Title = "Верстка", ProjectId = 1, AssignedToId = 2,
                    Status = "В работе", DueDate = DateTime.Now.AddDays(3) },
            new() { Id = 3, Title = "Архитектура", ProjectId = 2, AssignedToId = 2,
                    Status = "В работе", DueDate = DateTime.Now.AddDays(7) }
        };

        UpdateProjectCounters();
    }

    private void UpdateProjectCounters()
    {
        foreach (var project in _projects)
        {
            var projectTasks = _tasks.Where(t => t.ProjectId == project.Id).ToList();
            project.TaskIds = projectTasks.Select(t => t.Id).ToList();
            project.CompletedTasks = projectTasks.Count(t => t.Status == "Завершена");
        }
    }

    // Проекты
    public List<Project> GetAllProjects() => _projects;
    public Project? GetProject(int id) => _projects.FirstOrDefault(p => p.Id == id);
    public void AddProject(Project project)
    {
        project.Id = _projects.Count > 0 ? _projects.Max(p => p.Id) + 1 : 1;
        _projects.Add(project);
    }
    public void UpdateProject(Project project)
    {
        var existing = GetProject(project.Id);
        if (existing != null)
        {
            existing.Name = project.Name;
            existing.Description = project.Description;
            existing.StartDate = project.StartDate;
            existing.EndDate = project.EndDate;
            existing.Status = project.Status;
        }
    }
    public void DeleteProject(int id)
    {
        var project = GetProject(id);
        if (project != null)
        {
            var tasksToDelete = _tasks.Where(t => t.ProjectId == id).ToList();
            foreach (var task in tasksToDelete) _tasks.Remove(task);
            _projects.Remove(project);
        }
    }

    // Задачи
    public List<TaskItem> GetAllTasks() => _tasks;
    public List<TaskItem> GetTasksByProject(int projectId) =>
        _tasks.Where(t => t.ProjectId == projectId).ToList();
    public TaskItem? GetTask(int id) => _tasks.FirstOrDefault(t => t.Id == id);
    public void AddTask(TaskItem task)
    {
        task.Id = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
        _tasks.Add(task);
        UpdateProjectCounters();
    }
    public void UpdateTask(TaskItem task)
    {
        var existing = GetTask(task.Id);
        if (existing != null)
        {
            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.AssignedToId = task.AssignedToId;
            existing.Status = task.Status;
            existing.Priority = task.Priority;
            existing.DueDate = task.DueDate;
            if (task.Status == "Завершена" && existing.CompletedDate == null)
                existing.CompletedDate = DateTime.Now;
            UpdateProjectCounters();
        }
    }
    public void DeleteTask(int id)
    {
        var task = GetTask(id);
        if (task != null)
        {
            _tasks.Remove(task);
            UpdateProjectCounters();
        }
    }

    // Участники
    public List<TeamMember> GetAllMembers() => _members;
    public TeamMember? GetMember(int id) => _members.FirstOrDefault(m => m.Id == id);
    public void AddMember(TeamMember member)
    {
        member.Id = _members.Count > 0 ? _members.Max(m => m.Id) + 1 : 1;
        _members.Add(member);
    }

    // Статистика
    public int GetActiveProjectsCount() => _projects.Count(p => p.Status == "Активный");
    public int GetCompletedTasksCount() => _tasks.Count(t => t.Status == "Завершена");
    public int GetOverdueTasksCount() => _tasks.Count(t => t.IsOverdue);
    public double GetAverageProgress() => _projects.Average(p => p.Progress);
}