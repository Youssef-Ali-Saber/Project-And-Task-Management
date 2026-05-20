using Microsoft.AspNetCore.Identity;

namespace ProjectAndTaskManagement.Application.Interfaces;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(IdentityUser<Guid> user);
}
