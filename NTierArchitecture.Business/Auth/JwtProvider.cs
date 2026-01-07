using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NTierArchitecture.Business.Options;
using NTierArchitecture.Entity.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NTierArchitecture.Business.Auth;

public sealed class JwtProvider(
    IOptions<JwtOptions> options)
{
    public string CreateToken(User user, List<string> roles)
    {
        var claims = new List<Claim>()
        {
            new(ClaimTypes.NameIdentifier,user.Id.ToString()),
            new("userName",user.UserName!),
            new("fullName",user.FullName),
            new("email",user.Email!),
        };

        foreach (var role in roles)
        {
            var claim = new Claim(ClaimTypes.Role, role);
            claims.Add(claim);
        }
        ;

        var expires = DateTime.Now.AddDays(1);

        string secretKey = options.Value.SecretKey;
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512);

        JwtSecurityToken jwtSecurityToken = new(
            issuer: options.Value.Issuer,
            audience: options.Value.Audience,
            claims: claims,
            notBefore: DateTime.Now,
            expires: expires,
            signingCredentials: signingCredentials);

        JwtSecurityTokenHandler handler = new();
        var token = handler.WriteToken(jwtSecurityToken);

        return token;
    }
}
