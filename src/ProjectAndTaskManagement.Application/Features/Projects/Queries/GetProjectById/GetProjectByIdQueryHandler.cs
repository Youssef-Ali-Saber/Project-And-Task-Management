using MediatR;
using ProjectAndTaskManagement.Application.Common.Caching;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Projects;
using ProjectAndTaskManagement.Application.Interfaces;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdQueryHandler(
    IProjectRepository projectRepository,
    ICacheService cacheService)
    : IRequestHandler<GetProjectByIdQuery, Result<ProjectResult>>
{
    public async Task<Result<ProjectResult>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Project(request.Id);
        var cachedProject = await cacheService.GetAsync<ProjectResult>(cacheKey, cancellationToken);
        if (cachedProject is not null)
        {
            return Result<ProjectResult>.Success(cachedProject);
        }

        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);
        if (project == null)
        {
            return Result<ProjectResult>.Failure("Project not found");
        }

        var projectDto = new ProjectResult
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreationTime
        };

        await cacheService.SetAsync(cacheKey, projectDto, cancellationToken: cancellationToken);

        return Result<ProjectResult>.Success(projectDto);
    }
}
