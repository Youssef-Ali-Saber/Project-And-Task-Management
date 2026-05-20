using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ProjectAndTaskManagement.Application.Configurations;
using ProjectAndTaskManagement.Application.Interfaces;

namespace ProjectAndTaskManagement.Infrastructure.Services;

public class TokenService(
    JwtConfigurations jwtConfigs,
    UserManager<IdentityUser<Guid>> userManager) : ITokenService
{    
    public async Task<string> GenerateTokenAsync(IdentityUser<Guid> user)
    {
        var secretKey = jwtConfigs.Key;
    
        var key = Encoding.UTF8.GetBytes(secretKey);
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(jwtConfigs.ExpireInMinutes),
            Issuer = jwtConfigs.Issuer,
            Audience = jwtConfigs.Audience,
            SigningCredentials =
                new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}
