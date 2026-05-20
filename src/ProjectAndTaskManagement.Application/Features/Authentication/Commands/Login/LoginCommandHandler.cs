using MediatR;
using Microsoft.AspNetCore.Identity;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Authentication;
using ProjectAndTaskManagement.Application.Interfaces;

namespace ProjectAndTaskManagement.Application.Features.Authentication.Commands.Login;

public class LoginCommandHandler(
    UserManager<IdentityUser<Guid>> userManager,
    ITokenService tokenService) : IRequestHandler<LoginCommand, Result<LoginResult>>
{
    public async Task<Result<LoginResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find user by email
        var user = await userManager.FindByEmailAsync(request.Email.Trim().ToLowerInvariant());
        if (user == null)
        {
            return Result<LoginResult>.Failure("Invalid email or password");
        }

        // Check if user account is locked
        if (await userManager.IsLockedOutAsync(user))
        {
            return Result<LoginResult>.Failure("Account is temporarily locked. Please try again later");
        }

        // Verify password using constant-time comparison
        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            // Increment failed login attempt
            await userManager.AccessFailedAsync(user);
            return Result<LoginResult>.Failure("Invalid email or password");
        }
        
        // Check if user is enabled/active
        if (user is { LockoutEnabled: false, LockoutEnd: not null } && user.LockoutEnd > DateTime.UtcNow)
        {
            return Result<LoginResult>.Failure("User account is disabled");
        }

        // Reset failed login attempts on successful authentication
        if (user.AccessFailedCount > 0)
        {
            await userManager.ResetAccessFailedCountAsync(user);
        }

        // Generate authentication token
        var token = await tokenService.GenerateTokenAsync(user);
        
        // Return successful login result with user details
        return Result<LoginResult>.Success(new LoginResult(
            token, 
            user.UserName ?? string.Empty, 
            user.Email ?? string.Empty
        ));
    }
}
