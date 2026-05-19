using ProjectAndTaskManagement.Domain.Entities.Base;

namespace ProjectAndTaskManagement.Domain.Entities.Projects;

public class Project : FullAuditedEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public List<ProjectTask> Tasks { get; set; } = new();
}
