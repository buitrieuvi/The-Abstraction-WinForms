using TheAbstraction.BUS;
using TheAbstraction.DTO;

namespace TheAbstraction.Views
{
    public partial class Login : Form
    {
        private readonly AuthService authService = new();

        public Login()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            password.UseSystemPasswordChar = true;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var userName = username.Text.Trim();
            var passwordText = password.Text;

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(passwordText))
            {
                ShowMessage("Vui lòng nhập tên đăng nhập và mật khẩu.", isError: true);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Đang đăng nhập...";
            ShowMessage("Đang kết nối đến máy chủ...", isError: false);

            try
            {
                var result = await authService.LoginAsync(new LoginRequest
                {
                    UserName = userName,
                    Password = passwordText
                });

                if (!result.Success)
                {
                    ShowMessage(result.Message, isError: true);
                    return;
                }

                ShowMessage("Đăng nhập thành công.", isError: false);
                MessageBox.Show(this, "Đăng nhập thành công!", "The Abstraction",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (HttpRequestException)
            {
                ShowMessage("Không thể kết nối máy chủ. Hãy kiểm tra API đang chạy và địa chỉ API.", isError: true);
            }
            catch (TaskCanceledException)
            {
                ShowMessage("Yêu cầu đăng nhập quá thời gian chờ. Vui lòng thử lại.", isError: true);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "ĐĂNG NHẬP";
            }
        }

        private void ShowMessage(string message, bool isError)
        {
            textResult.Text = message;
            textResult.ForeColor = isError ? Color.Firebrick : Color.SeaGreen;
        }
    }
}
