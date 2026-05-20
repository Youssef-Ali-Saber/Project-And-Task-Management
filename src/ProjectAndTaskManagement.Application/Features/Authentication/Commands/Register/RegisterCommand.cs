using FluentValidation;
using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;

namespace ProjectAndTaskManagement.Application.Features.Authentication.Commands.Register;

public record RegisterCommand(string Username, string Email, string Password) : IRequest<Result>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("Username is required");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress();

        //  "Passwords must have at least one non alphanumeric character.",
        // "Passwords must have at least one digit ('0'-'9').",
        // "Passwords must have at least one uppercase ('A'-'Z')."
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$")
            .WithMessage("Password must be at least 6 characters long and contain at least one uppercase letter, one lowercase letter, one digit and one special character");
            
    }
}