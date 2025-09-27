using Microsoft.IdentityModel.Tokens;

namespace M03.SecureRESTAPIWithJWTAuthentication.Responses;

public sealed class TokenResponse
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime Expires { get; set; }

}