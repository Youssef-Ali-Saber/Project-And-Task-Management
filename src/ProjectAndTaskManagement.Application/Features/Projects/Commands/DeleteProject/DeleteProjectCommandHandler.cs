using MediatR;
using ProjectAndTaskManagement.Application.Common.Caching;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Interfaces;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService)
    : IRequestHandler<DeleteProjectCommand, Result>
{
    public async Task<Result> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);
        if (project == null)
        {
            return Result.Failure("Project not found");
        }

        projectRepository.Delete(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(CacheKeys.Project(project.Id), cancellationToken);
        await cacheService.RemoveByPatternAsync(CacheKeys.ProjectsPagePattern, cancellationToken);
        await cacheService.RemoveByPatternAsync(CacheKeys.ProjectTasksPagePattern(project.Id), cancellationToken);

        return Result.Success();
    }
}
