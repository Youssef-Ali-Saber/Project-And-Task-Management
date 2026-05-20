using ProjectAndTaskManagement.Domain.Entities.Base;

namespace ProjectAndTaskManagement.Domain.Entities.Projects;

public class Project : FullAuditedEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // Navigation property
    public List<ProjectTask> Tasks { get; set; } = new();
}
