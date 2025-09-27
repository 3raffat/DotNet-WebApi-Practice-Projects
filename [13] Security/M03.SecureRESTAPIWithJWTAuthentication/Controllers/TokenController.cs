using M03.SecureRESTAPIWithJWTAuthentication.Requests;
using M03.SecureRESTAPIWithJWTAuthentication.Services;
using Microsoft.AspNetCore.Mvc;

namespace M03.SecureRESTAPIWithJWTAuthentication.Controllers;

[ApiController]
[Route("api/token")]
public class TokenController(IJwtTokenProvider _tokenProvider) : ControllerBase
{
    [HttpPost("generate")]
    public IActionResult GenerateToken(GenerateTokenRequest request)
    {
        return Ok(_tokenProvider.GenerateJwtToken(request));
    }

}