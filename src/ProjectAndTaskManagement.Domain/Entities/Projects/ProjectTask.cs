using ProjectAndTaskManagement.Domain.Entities.Base;
using ProjectAndTaskManagement.Domain.Enums;
using ProjectAndTaskManagement.Domain.Enums.Projects;

namespace ProjectAndTaskManagement.Domain.Entities.Projects;

public class ProjectTask : FullAuditedEntity<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Pending;
    public ProjectTaskPriority Priority { get; set; } = ProjectTaskPriority.Normal;
    public DateTime? DueDate { get; set; }
    
    // Foreign key and navigation property
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
}
