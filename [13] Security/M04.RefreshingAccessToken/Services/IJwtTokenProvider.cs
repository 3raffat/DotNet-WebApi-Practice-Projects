using M04.RefreshingAccessToken.Requests;
using M04.RefreshingAccessToken.Responses;

namespace M04.RefreshingAccessToken.Services;

public interface IJwtTokenProvider
{
    TokenResponse GenerateJwtToken(GenerateTokenRequest request);
}
