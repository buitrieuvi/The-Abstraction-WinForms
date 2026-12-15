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

    public void Dispose() => repository.Dispose();
}
