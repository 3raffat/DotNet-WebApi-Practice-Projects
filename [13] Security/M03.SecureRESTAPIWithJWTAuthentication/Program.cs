using M03.SecureRESTAPIWithJWTAuthentication.Extensions;
using M03.SecureRESTAPIWithJWTAuthentication.Permissions;
using M03.SecureRESTAPIWithJWTAuthentication.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddScoped<IJwtTokenProvider, JwtTokenProvider>();

builder.Services.AddPolicyAuthorization();


var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
