using Microsoft.EntityFrameworkCore;
using ProjectAndTaskManagement.Domain.Entities.Projects;
using ProjectAndTaskManagement.Domain.Interfaces;
using ProjectAndTaskManagement.Infrastructure.Data;

namespace ProjectAndTaskManagement.Infrastructure.Repositories;

public class ProjectRepository(ApplicationDbContext dbContext)
    : GenericRepository<Project, Guid>(dbContext), IProjectRepository
{
}
