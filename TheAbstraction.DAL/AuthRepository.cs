using TheAbstraction.DTO;

namespace TheAbstraction.DAL;

public sealed class AuthRepository : IDisposable
{
    private readonly AuthApiClient apiClient = new();

    public Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default) =>
        apiClient.LoginAsync(request, cancellationToken);

    public void Dispose() => apiClient.Dispose();
}
