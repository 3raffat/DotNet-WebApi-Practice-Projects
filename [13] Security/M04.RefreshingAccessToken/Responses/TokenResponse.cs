using Microsoft.IdentityModel.Tokens;

namespace M04.RefreshingAccessToken.Responses;

public sealed class TokenResponse
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime Expires { get; set; }

}