using M04.RefreshingAccessToken.Extensions;
using M04.RefreshingAccessToken.Permissions;
using M04.RefreshingAccessToken.Services;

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
