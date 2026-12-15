using TheAbstraction.DAL;
using TheAbstraction.DTO;

namespace TheAbstraction.BUS;

public sealed class AuthService : IDisposable
{
    private readonly AuthRepository repository = new();

    public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
            return new LoginResult(false, "Vui lòng nhập tên đăng nhập và mật khẩu.");

        return await repository.LoginAsync(request, cancellationToken);
    }

    public Task<UserProfile> GetProfileAsync(string userName, string token, CancellationToken cancellationToken = default) =>
        repository.GetProfileAsync(userName, token, cancellationToken);

    public void Dispose() => repository.Dispose();
}
