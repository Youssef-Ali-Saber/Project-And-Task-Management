using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Tasks;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public class GetTasksByProjectQueryHandler(
    IProjectRepository projectRepository,
    IProjectTaskRepository taskRepository) 
    : IRequestHandler<GetTasksByProjectQuery, Result<PaginatedList<ProjectTaskResult>>>
{
    public async Task<Result<PaginatedList<ProjectTaskResult>>> Handle(GetTasksByProjectQuery request, CancellationToken cancellationToken)
    {
        var projectExists = await projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (projectExists == null)
        {
            return Result<PaginatedList<ProjectTaskResult>>.Failure("Project not found");
        }

        var (tasks, totalCount) = await taskRepository.GetPagedByProjectIdAsync(request.ProjectId, request.PageNumber, request.PageSize, cancellationToken);

        var taskDtos = tasks.Select(t => new ProjectTaskResult
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            DueDate = t.DueDate,
            ProjectId = t.ProjectId
        }).ToList();

        var paginatedList = new PaginatedList<ProjectTaskResult>(taskDtos, totalCount, request.PageNumber, request.PageSize);

        return Result<PaginatedList<ProjectTaskResult>>.Success(paginatedList);
    }
}
