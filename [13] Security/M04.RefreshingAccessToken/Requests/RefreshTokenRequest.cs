namespace M04.RefreshingAccessToken.Requests;

public sealed class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}