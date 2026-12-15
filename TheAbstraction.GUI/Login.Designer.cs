namespace TheAbstraction.Views
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;
        private Panel card;
        private Label title;
        private Label subtitle;
        private Label usernameLabel;
        private Label passwordLabel;
        private AntdUI.Input username;
        private AntdUI.Input password;
        private AntdUI.Button btnLogin;
        private TextBox textResult;
        private Label brand;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                authService.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            card = new Panel();
            brand = new Label();
            title = new Label();
            subtitle = new Label();
            usernameLabel = new Label();
            username = new AntdUI.Input();
            passwordLabel = new Label();
            password = new AntdUI.Input();
            textResult = new TextBox();
            btnLogin = new AntdUI.Button();
            card.SuspendLayout();
            SuspendLayout();
            // 
            // card
            // 
            card.BackColor = Color.White;
            card.Controls.Add(brand);
            card.Controls.Add(title);
            card.Controls.Add(subtitle);
            card.Controls.Add(usernameLabel);
            card.Controls.Add(username);
            card.Controls.Add(passwordLabel);
            card.Controls.Add(password);
            card.Controls.Add(textResult);
            card.Controls.Add(btnLogin);
            card.Location = new Point(340, 78);
            card.Name = "card";
            card.Size = new Size(420, 494);
            card.TabIndex = 0;
            // 
            // brand
            // 
            brand.AutoSize = true;
            brand.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            brand.ForeColor = Color.FromArgb(22, 119, 255);
            brand.Location = new Point(40, 34);
            brand.Name = "brand";
            brand.Size = new Size(114, 15);
            brand.TabIndex = 0;
            brand.Text = "THE ABSTRACTION";
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(31, 41, 55);
            title.Location = new Point(37, 72);
            title.Name = "title";
            title.Size = new Size(194, 45);
            title.TabIndex = 1;
            title.Text = "Chào mừng";
            // 
            // subtitle
            // 
            subtitle.AutoSize = true;
            subtitle.Font = new Font("Segoe UI", 10F);
            subtitle.ForeColor = Color.FromArgb(107, 114, 128);
            subtitle.Location = new Point(41, 125);
            subtitle.Name = "subtitle";
            subtitle.Size = new Size(285, 19);
            subtitle.TabIndex = 2;
            subtitle.Text = "Đăng nhập để tiếp tục vào tài khoản của bạn";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            usernameLabel.ForeColor = Color.FromArgb(55, 65, 81);
            usernameLabel.Location = new Point(41, 177);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(88, 15);
            usernameLabel.TabIndex = 3;
            usernameLabel.Text = "Tên đăng nhập";
            // 
            // username
            // 
            username.Location = new Point(41, 200);
            username.Name = "username";
            username.PlaceholderText = "Nhập tên đăng nhập";
            username.Size = new Size(338, 44);
            username.TabIndex = 0;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            passwordLabel.ForeColor = Color.FromArgb(55, 65, 81);
            passwordLabel.Location = new Point(41, 267);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(59, 15);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Mật khẩu";
            // 
            // password
            // 
            password.Location = new Point(41, 290);
            password.Name = "password";
            password.PlaceholderText = "Nhập mật khẩu";
            password.Size = new Size(338, 44);
            password.TabIndex = 1;
            // 
            // textResult
            // 
            textResult.BackColor = Color.White;
            textResult.BorderStyle = BorderStyle.None;
            textResult.Font = new Font("Segoe UI", 9F);
            textResult.Location = new Point(42, 348);
            textResult.Multiline = true;
            textResult.Name = "textResult";
            textResult.ReadOnly = true;
            textResult.Size = new Size(337, 35);
            textResult.TabIndex = 2;
            textResult.TabStop = false;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(41, 389);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(338, 48);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.Click += btnLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 251);
            ClientSize = new Size(1100, 650);
            Controls.Add(card);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập | The Abstraction";
            card.ResumeLayout(false);
            card.PerformLayout();
            ResumeLayout(false);
        }
    }
}
