using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Projects;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Projects.Queries.GetAllProjects;

public class GetAllProjectsQueryHandler(IProjectRepository projectRepository) 
    : IRequestHandler<GetAllProjectsQuery, Result<PaginatedList<ProjectResult>>>
{
    public async Task<Result<PaginatedList<ProjectResult>>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        var (projects, totalCount) = await projectRepository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        var projectDtos = projects.Select(p => new ProjectResult
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreationTime
        }).ToList();

        var paginatedList = new PaginatedList<ProjectResult>(projectDtos, totalCount, request.PageNumber, request.PageSize);

        return Result<PaginatedList<ProjectResult>>.Success(paginatedList);
    }
}
