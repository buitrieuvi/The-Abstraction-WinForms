using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using TheAbstraction.DTO;

namespace TheAbstraction.DAL;

public sealed class AuthApiClient : IDisposable
{
    private readonly HttpClient httpClient;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public AuthApiClient()
    {
        var configuredUrl = Environment.GetEnvironmentVariable("THE_ABSTRACTION_API_URL");
        var baseUrl = string.IsNullOrWhiteSpace(configuredUrl)
            ? "http://localhost:5219/"
            : configuredUrl.TrimEnd('/') + "/";

        httpClient = new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromSeconds(20) };
    }

    public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/v1/auth/login", request, JsonOptions, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            return new LoginResult(false, ReadError(body) ?? "Tên đăng nhập hoặc mật khẩu không đúng.");

        var data = JsonSerializer.Deserialize<LoginResponse>(body, JsonOptions);
        if (string.IsNullOrWhiteSpace(data?.EffectiveToken))
            return new LoginResult(false, "Máy chủ không trả về JWT hợp lệ.");

        return new LoginResult(true, "Đăng nhập thành công.", data.EffectiveToken);
    }

    public async Task<UserProfile> GetProfileAsync(string userName, string token, CancellationToken cancellationToken = default)
    {
        using var lookupRequest = new HttpRequestMessage(HttpMethod.Get,
            $"api/v1/users?userName={Uri.EscapeDataString(userName)}");
        lookupRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var lookupResponse = await httpClient.SendAsync(lookupRequest, cancellationToken);
        lookupResponse.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await lookupResponse.Content.ReadAsStringAsync(cancellationToken));
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Array)
            root = root.EnumerateArray().FirstOrDefault();
        else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var data))
        {
            root = data;
            if (root.ValueKind == JsonValueKind.Array)
                root = root.EnumerateArray().FirstOrDefault();
        }

        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("id", out var idElement))
            throw new InvalidDataException("Không tìm thấy ID người dùng trong kết quả tra cứu.");

        var userId = idElement.GetString();
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidDataException("API trả về ID người dùng không hợp lệ.");

        using var profileRequest = new HttpRequestMessage(HttpMethod.Get,
            $"api/v1/users/{Uri.EscapeDataString(userId)}/profile");
        profileRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var profileResponse = await httpClient.SendAsync(profileRequest, cancellationToken);
        profileResponse.EnsureSuccessStatusCode();

        var profileJson = await profileResponse.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<UserProfile>(profileJson, JsonOptions)
            ?? throw new InvalidDataException("Không đọc được hồ sơ người dùng.");
    }

    private static string? ReadError(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return null;

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            foreach (var property in new[] { "message", "error", "title", "detail" })
                if (root.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String)
                    return value.GetString();
        }
        catch (JsonException) { }

        return body.Length <= 240 ? body : body[..240];
    }

    public void Dispose() => httpClient.Dispose();
}
