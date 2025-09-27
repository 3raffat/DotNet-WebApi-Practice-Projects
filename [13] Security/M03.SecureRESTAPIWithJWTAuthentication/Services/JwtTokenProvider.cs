using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using M03.SecureRESTAPIWithJWTAuthentication.Requests;
using M03.SecureRESTAPIWithJWTAuthentication.Responses;
using M03.SecureRESTAPIWithJWTAuthentication.Settings;
using Microsoft.IdentityModel.Tokens;

namespace M03.SecureRESTAPIWithJWTAuthentication.Services;

public class JwtTokenProvider(IConfiguration _configuration) : IJwtTokenProvider
{
    public TokenResponse GenerateJwtToken(GenerateTokenRequest request)
    {
        var JwtSetting = _configuration.GetSection(JwtSettings.name).Get<JwtSettings>();
        var expiry = DateTime.UtcNow.AddMinutes(JwtSetting!.TokenExpirationInMinutes);

        var claims = new List<Claim>
        {
        new(JwtRegisteredClaimNames.Sub,request.Id),
        new (JwtRegisteredClaimNames.Email,request.Email),
        new (JwtRegisteredClaimNames.FamilyName,request.LastName),
        new (JwtRegisteredClaimNames.GivenName,request.FirstName),
        };

        foreach (var role in request.Roles)
        {
            claims.Add(new(ClaimTypes.Role, role));
        }

        foreach (var permission in request.Permissions)
        {
            claims.Add(new("permission", permission));
        }
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSetting.SecretKey));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiry,
            Issuer = JwtSetting.Issuer,
            Audience = JwtSetting.Audience,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature),
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(descriptor);
        return new TokenResponse
        {
            AccessToken = tokenHandler.WriteToken(securityToken),
            RefreshToken = "d7a93d7a9c0f1b2e4f6a8d0c1e9f2a4b6d8cc0f1b2e4f6a8",
            Expires = expiry
        };
    }
}