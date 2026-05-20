using ProjectAndTaskManagement.Domain.Entities.Projects;

namespace ProjectAndTaskManagement.Application.Dtos.Projects;

public class ProjectResult
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public static ProjectResult FromEntity(Project project)
    {
        return new ProjectResult
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreationTime
        };
    }
}
