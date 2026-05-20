using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using ProjectAndTaskManagement.Application.Interfaces;

namespace ProjectAndTaskManagement.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid? UserId
    {
        get
        {
            var userIdClaim = FindFirstValue(JwtRegisteredClaimNames.Sub, ClaimTypes.NameIdentifier);

            if (Guid.TryParse(userIdClaim, out var parsedId))
            {
                return parsedId;
            }

            return null;
        }
    }

    public string UserName => FindFirstValue(JwtRegisteredClaimNames.UniqueName, ClaimTypes.Name) ?? string.Empty;

    public string Email => FindFirstValue(JwtRegisteredClaimNames.Email, ClaimTypes.Email) ?? string.Empty;

    private string? FindFirstValue(params string[] claimTypes)
    {
        var user = httpContextAccessor.HttpContext?.User;

        return claimTypes
            .Select(claimType => user?.FindFirst(claimType)?.Value)
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
    }
}
