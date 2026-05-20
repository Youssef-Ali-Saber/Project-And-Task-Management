using ProjectAndTaskManagement.Domain.Enums.Projects;

namespace ProjectAndTaskManagement.Application.Dtos.Tasks;

public class ProjectTaskResult
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectTaskStatus Status { get; set; }
    public ProjectTaskPriority Priority { get; set; }
    public DateOnly? DueDate { get; set; }
    public Guid ProjectId { get; set; }
}
