using FluentValidation;
using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Domain.Enums.Projects;

namespace ProjectAndTaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusCommand(Guid Id, ProjectTaskStatus Status) : IRequest<Result>;

public class UpdateTaskStatusCommandValidator : AbstractValidator<UpdateTaskStatusCommand>
{
    public UpdateTaskStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Task id is required");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Task status is invalid");
    }
}
