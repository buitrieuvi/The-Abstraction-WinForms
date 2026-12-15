using System.Text.Json.Serialization;

namespace TheAbstraction.DTO;

public sealed class LoginRequest
{
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; set; }

    [JsonIgnore]
    public string? EffectiveToken => Token ?? AccessToken;
}

public sealed record LoginResult(bool Success, string Message, string? Token = null);
