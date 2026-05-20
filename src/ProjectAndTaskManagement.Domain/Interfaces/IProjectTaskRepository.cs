using ProjectAndTaskManagement.Domain.Entities.Projects;

namespace ProjectAndTaskManagement.Domain.Interfaces;

public interface IProjectTaskRepository : IGenericRepository<ProjectTask, Guid>
{
    Task<(List<ProjectTask> Items, int TotalCount)> GetPagedByProjectIdAsync(Guid projectId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
