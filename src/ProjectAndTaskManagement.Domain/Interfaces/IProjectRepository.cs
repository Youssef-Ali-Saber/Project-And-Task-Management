using ProjectAndTaskManagement.Domain.Entities.Projects;

namespace ProjectAndTaskManagement.Domain.Interfaces;

public interface IProjectRepository : IGenericRepository<Project, Guid>
{
}
