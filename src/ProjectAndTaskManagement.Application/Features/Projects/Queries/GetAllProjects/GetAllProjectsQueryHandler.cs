using MediatR;
using ProjectAndTaskManagement.Application.Common.Caching;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Projects;
using ProjectAndTaskManagement.Application.Interfaces;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Projects.Queries.GetAllProjects;

public class GetAllProjectsQueryHandler(
    IProjectRepository projectRepository,
    ICacheService cacheService)
    : IRequestHandler<GetAllProjectsQuery, Result<PaginatedList<ProjectResult>>>
{
    public async Task<Result<PaginatedList<ProjectResult>>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.ProjectsPage(request.PageNumber, request.PageSize);
        var cachedProjects = await cacheService.GetAsync<PaginatedList<ProjectResult>>(cacheKey, cancellationToken);
        if (cachedProjects is not null)
        {
            return Result<PaginatedList<ProjectResult>>.Success(cachedProjects);
        }

        var (projects, totalCount) = await projectRepository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        var projectDtos = projects.Select(p => new ProjectResult
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreationTime
        }).ToList();

        var paginatedList = new PaginatedList<ProjectResult>(projectDtos, totalCount, request.PageNumber, request.PageSize);
        await cacheService.SetAsync(cacheKey, paginatedList, cancellationToken: cancellationToken);

        return Result<PaginatedList<ProjectResult>>.Success(paginatedList);
    }
}
