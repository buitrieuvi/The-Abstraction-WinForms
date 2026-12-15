using TheAbstraction.BUS;
using TheAbstraction.DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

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
            username.Text = "buitrieuvi";
            password.Text = "000210@Vi";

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

                var profile = await authService.GetProfileAsync(userName, result.Token!);
                var profileForm = new Profile(profile);
                Hide();
                profileForm.FormClosed += (_, _) => Close();
                profileForm.Show();
            }
            catch (HttpRequestException)
            {
                ShowMessage("Đăng nhập thành công nhưng không tải được hồ sơ. Hãy kiểm tra API người dùng.", isError: true);
            }
            catch (InvalidDataException ex)
            {
                ShowMessage(ex.Message, isError: true);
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
