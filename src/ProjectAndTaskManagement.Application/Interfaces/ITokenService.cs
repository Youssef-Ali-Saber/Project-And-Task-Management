using Microsoft.AspNetCore.Identity;

namespace ProjectAndTaskManagement.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(IdentityUser<Guid> user);
}
