using M03.SecureRESTAPIWithJWTAuthentication.Requests;
using M03.SecureRESTAPIWithJWTAuthentication.Responses;

namespace M03.SecureRESTAPIWithJWTAuthentication.Services;

public interface IJwtTokenProvider
{
    TokenResponse GenerateJwtToken(GenerateTokenRequest request);
}
