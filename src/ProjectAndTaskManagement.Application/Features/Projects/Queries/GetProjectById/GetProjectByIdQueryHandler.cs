using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Projects;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdQueryHandler(IProjectRepository projectRepository) 
    : IRequestHandler<GetProjectByIdQuery, Result<ProjectResult>>
{
    public async Task<Result<ProjectResult>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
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

        return Result<ProjectResult>.Success(projectDto);
    }
}
