using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace M04.RefreshingAccessToken.Extensions;


public static class JwtExtension
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(_options =>
     {
         _options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
         _options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
     }).AddJwtBearer(_options =>
     {

         var JwtSettings = configuration.GetSection("JwtSettings");
         _options.TokenValidationParameters = new()
         {
             ValidateIssuer = true,
             ValidateAudience = true,
             ValidateLifetime = true,
             ValidateIssuerSigningKey = true,
             ValidIssuer = JwtSettings["Issuer"],
             ValidAudience = JwtSettings["Audience"],
             ClockSkew = TimeSpan.Zero,
             IssuerSigningKey =
             new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSettings["SecretKey"]!)),
         };
     });

        return services;
    }
}