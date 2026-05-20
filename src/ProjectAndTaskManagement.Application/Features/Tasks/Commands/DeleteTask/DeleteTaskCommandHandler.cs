using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler(
    IProjectTaskRepository taskRepository,
    IUnitOfWork unitOfWork) 
    : IRequestHandler<DeleteTaskCommand, Result>
{
    public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (task == null)
        {
            return Result.Failure("Task not found");
        }

        taskRepository.Delete(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
