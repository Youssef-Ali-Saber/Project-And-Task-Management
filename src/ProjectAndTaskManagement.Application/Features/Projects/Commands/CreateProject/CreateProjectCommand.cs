using FluentValidation;
using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;

namespace ProjectAndTaskManagement.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(string Name, string? Description) : IRequest<Result<Guid>>;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Project name is required")
            .MaximumLength(200)
            .WithMessage("Project name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Project description must not exceed 2000 characters");
    }
}
