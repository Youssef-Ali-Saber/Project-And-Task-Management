using Microsoft.EntityFrameworkCore;
using ProjectAndTaskManagement.Domain.Entities.Projects;
using ProjectAndTaskManagement.Domain.Interfaces;
using ProjectAndTaskManagement.Infrastructure.Data;

namespace ProjectAndTaskManagement.Infrastructure.Repositories;

public class ProjectTaskRepository(ApplicationDbContext dbContext)
    : GenericRepository<ProjectTask, Guid>(dbContext), IProjectTaskRepository
{
    public async Task<(List<ProjectTask> Items, int TotalCount)> GetPagedByProjectIdAsync(Guid projectId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var count = await DbContext.ProjectTasks
            .Where(t => t.ProjectId == projectId)
            .CountAsync(cancellationToken);

        var items = await DbContext.ProjectTasks
            .Where(t => t.ProjectId == projectId)
            .OrderByDescending(t => t.CreationTime)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, count);
    }
}
