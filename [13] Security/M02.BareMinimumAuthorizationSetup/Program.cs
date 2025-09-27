using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication()
                 .AddCookie(); // AddJwtBearer , AddOpenId , .......
builder.Services.AddAuthorization(_options=>
{
    _options.AddPolicy("supervisor-with-driver-license-A",policy=>
    {
        policy.RequireClaim("driver-license-class", "A");
        policy.RequireRole("supervisor");
    });
});
var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
// fack login
app.MapGet("/login", async (HttpContext httpContext) =>
{
    List<Claim> claims = [
        new ("name","mhmd 3raffat"),
        new("email","3raffat@example.com"),
        new("sub",Guid.NewGuid().ToString()),
        new(ClaimTypes.Role,"supervisor"),
        new("driver-license-class","A")
    ];

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    await httpContext.SignInAsync(
        scheme: CookieAuthenticationDefaults.AuthenticationScheme,
        principal
    );
});

app.MapGet("/logout", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync();
});

app.MapGet("/user", [Authorize](HttpContext httpContext) =>
{
         var principal = httpContext.User;

        var claims = principal.Claims.Select(c => new { c.Type, c.Value });

  
   

    return Results.Ok(claims);
});
app.MapGet("/secure", () => "secure page").RequireAuthorization();
/// 1
app.MapGet("/supervisor-only-1",()=>"secure page supervisor and admin - only").RequireAuthorization(x=>x.RequireRole("admin","supervisor"));
app.MapGet("/admin-only-1",()=>"secure page admin-only").RequireAuthorization(x=>x.RequireRole("admin"));
/// 2
app.MapGet("/supervisor-only-2",[Authorize(Roles ="admin,supervisor")]()=>"secure page supervisor and admin - only");
app.MapGet("/admin-only-2", [Authorize(Roles = "admin")] () => "secure page admin-only");

app.MapGet("/account/login", () => "login page");

app.MapGet("/drive/bus-1", () =>
{
    return Results.Ok("only class A dirver can drive bus");
}).RequireAuthorization(x => x.RequireClaim("driver-license-class", "A"));

app.MapGet("/drive/bus-2",()=>
{
    return Results.Ok("only class A dirver can drive bus");
}).RequireAuthorization("supervisor-with-driver-license-A");
app.Run();
