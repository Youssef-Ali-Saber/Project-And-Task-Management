using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Domain.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectCommandHandler(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) 
    : IRequestHandler<UpdateProjectCommand, Result>
{
    public async Task<Result> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure("Project name is required");
        }

        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken);
        if (project == null)
        {
            return Result.Failure("Project not found");
        }

        project.Name = request.Name.Trim();
        project.Description = request.Description?.Trim();

        projectRepository.Update(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
