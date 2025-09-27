namespace M03.SecureRESTAPIWithJWTAuthentication.Requests;

public sealed class GenerateTokenRequest
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = [];
    public List<string> Roles { get; set; } = [];
}