namespace M03.SecureRESTAPIWithJWTAuthentication.Settings;

public class JwtSettings
{
    public static string name = "JwtSettings";
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int TokenExpirationInMinutes { get; set; }
}
