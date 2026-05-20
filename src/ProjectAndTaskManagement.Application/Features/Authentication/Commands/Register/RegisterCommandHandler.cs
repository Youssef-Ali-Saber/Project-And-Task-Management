using MediatR;
using Microsoft.AspNetCore.Identity;
using ProjectAndTaskManagement.Application.Common.Models;

namespace ProjectAndTaskManagement.Application.Features.Authentication.Commands.Register;

public class RegisterCommandHandler(UserManager<IdentityUser<Guid>> userManager) 
    : IRequestHandler<RegisterCommand, Result>
{
    public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var userExists = await userManager.FindByEmailAsync(request.Email);
        if (userExists != null)
        {
            return Result.Failure("User already exists");
        }

        var user = new IdentityUser<Guid>
        {
            UserName = request.Username,
            Email = request.Email
        };

        var result = await userManager.CreateAsync(user, request.Password);
        
        if (!result.Succeeded)
        {
            return Result.Failure(result.Errors.Select(e => e.Description).ToList());
        }

        return Result.Success();
    }
}
