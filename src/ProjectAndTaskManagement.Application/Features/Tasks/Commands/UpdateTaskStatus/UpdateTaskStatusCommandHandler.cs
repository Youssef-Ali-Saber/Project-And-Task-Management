using MediatR;
using ProjectAndTaskManagement.Application.Common.Caching;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Interfaces;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler(
    IProjectTaskRepository taskRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService)
    : IRequestHandler<UpdateTaskStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (task == null)
        {
            return Result.Failure("Task not found");
        }

        task.Status = request.Status;

        taskRepository.Update(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        await cacheService.RemoveByPatternAsync(CacheKeys.ProjectTasksPagePattern(task.ProjectId), cancellationToken);

        return Result.Success();
    }
}
