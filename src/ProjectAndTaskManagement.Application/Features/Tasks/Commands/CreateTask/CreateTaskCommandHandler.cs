using MediatR;
using ProjectAndTaskManagement.Application.Common.Caching;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Interfaces;
using ProjectAndTaskManagement.Domain.Entities.Projects;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler(
    IProjectRepository projectRepository,
    IProjectTaskRepository taskRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService)
    : IRequestHandler<CreateTaskCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result<Guid>.Failure("Task title is required");
        }

        var projectExists = await projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (projectExists == null)
        {
            return Result<Guid>.Failure("Associated project not found");
        }

        var task = new ProjectTask
        {
            ProjectId = request.ProjectId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = request.Status,
            Priority = request.Priority,
            DueDate = request.DueDate
        };

        await taskRepository.AddAsync(task, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveByPatternAsync(CacheKeys.ProjectTasksPagePattern(request.ProjectId), cancellationToken);

        return Result<Guid>.Success(task.Id);
    }
}
