namespace TheAbstraction.GUI
{
    partial class Profile
    {
        private System.ComponentModel.IContainer components = null;
        private Panel topBar;
        private Label brandLabel;
        private Label pageLabel;
        private Panel coverPanel;
        private Panel profileCard;
        private Panel avatarPanel;
        private Label avatarInitials;
        private Label nameLabel;
        private Label userNameLabel;
        private Label headlineLabel;
        private Label rolesLabel;
        private Label sectionTitle;
        private TableLayoutPanel detailsTable;
        private Label bioValue;
        private Label locationValue;
        private Label pronounsValue;
        private Label birthdayValue;
        private Label websiteValue;
        private Label interestsValue;
        private Label themeValue;
        private Label accentValue;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            topBar = new Panel();
            brandLabel = new Label();
            pageLabel = new Label();
            coverPanel = new Panel();
            profileCard = new Panel();
            avatarPanel = new Panel();
            avatarInitials = new Label();
            nameLabel = new Label();
            userNameLabel = new Label();
            headlineLabel = new Label();
            rolesLabel = new Label();
            sectionTitle = new Label();
            detailsTable = new TableLayoutPanel();
            bioValue = new Label();
            locationValue = new Label();
            pronounsValue = new Label();
            birthdayValue = new Label();
            websiteValue = new Label();
            interestsValue = new Label();
            themeValue = new Label();
            accentValue = new Label();
            topBar.SuspendLayout();
            profileCard.SuspendLayout();
            avatarPanel.SuspendLayout();
            detailsTable.SuspendLayout();
            SuspendLayout();
            //
            // topBar
            //
            topBar.BackColor = Color.White;
            topBar.Controls.Add(brandLabel);
            topBar.Controls.Add(pageLabel);
            topBar.Dock = DockStyle.Top;
            topBar.Location = new Point(0, 0);
            topBar.Name = "topBar";
            topBar.Padding = new Padding(28, 0, 28, 0);
            topBar.Size = new Size(1000, 64);
            topBar.TabIndex = 0;
            //
            // brandLabel
            //
            brandLabel.AutoSize = true;
            brandLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            brandLabel.ForeColor = Color.FromArgb(22, 119, 255);
            brandLabel.Location = new Point(28, 23);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new Size(151, 19);
            brandLabel.TabIndex = 0;
            brandLabel.Text = "THE ABSTRACTION";
            //
            // pageLabel
            //
            pageLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLabel.AutoSize = true;
            pageLabel.Font = new Font("Segoe UI", 9F);
            pageLabel.ForeColor = Color.FromArgb(107, 114, 128);
            pageLabel.Location = new Point(884, 24);
            pageLabel.Name = "pageLabel";
            pageLabel.Size = new Size(86, 15);
            pageLabel.TabIndex = 1;
            pageLabel.Text = "HỒ SƠ CÁ NHÂN";
            //
            // coverPanel
            //
            coverPanel.BackColor = Color.FromArgb(22, 119, 255);
            coverPanel.Dock = DockStyle.Top;
            coverPanel.Location = new Point(0, 64);
            coverPanel.Name = "coverPanel";
            coverPanel.Size = new Size(1000, 150);
            coverPanel.TabIndex = 1;
            //
            // profileCard
            //
            profileCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            profileCard.BackColor = Color.White;
            profileCard.Controls.Add(detailsTable);
            profileCard.Controls.Add(sectionTitle);
            profileCard.Controls.Add(rolesLabel);
            profileCard.Controls.Add(headlineLabel);
            profileCard.Controls.Add(userNameLabel);
            profileCard.Controls.Add(nameLabel);
            profileCard.Controls.Add(avatarPanel);
            profileCard.Location = new Point(70, 172);
            profileCard.Name = "profileCard";
            profileCard.Padding = new Padding(28);
            profileCard.Size = new Size(860, 570);
            profileCard.TabIndex = 2;
            //
            // avatarPanel
            //
            avatarPanel.BackColor = Color.FromArgb(230, 240, 255);
            avatarPanel.Controls.Add(avatarInitials);
            avatarPanel.Location = new Point(32, 28);
            avatarPanel.Name = "avatarPanel";
            avatarPanel.Size = new Size(104, 104);
            avatarPanel.TabIndex = 0;
            //
            // avatarInitials
            //
            avatarInitials.Dock = DockStyle.Fill;
            avatarInitials.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            avatarInitials.ForeColor = Color.FromArgb(22, 119, 255);
            avatarInitials.Name = "avatarInitials";
            avatarInitials.TabIndex = 0;
            avatarInitials.Text = "U";
            avatarInitials.TextAlign = ContentAlignment.MiddleCenter;
            //
            // nameLabel
            //
            nameLabel.AutoEllipsis = true;
            nameLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            nameLabel.ForeColor = Color.FromArgb(31, 41, 55);
            nameLabel.Location = new Point(158, 30);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(650, 42);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "Tên người dùng";
            //
            // userNameLabel
            //
            userNameLabel.AutoEllipsis = true;
            userNameLabel.Font = new Font("Segoe UI", 10F);
            userNameLabel.ForeColor = Color.FromArgb(107, 114, 128);
            userNameLabel.Location = new Point(162, 77);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(640, 22);
            userNameLabel.TabIndex = 2;
            userNameLabel.Text = "@username  •  ID: —";
            //
            // headlineLabel
            //
            headlineLabel.AutoEllipsis = true;
            headlineLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headlineLabel.ForeColor = Color.FromArgb(55, 65, 81);
            headlineLabel.Location = new Point(162, 104);
            headlineLabel.Name = "headlineLabel";
            headlineLabel.Size = new Size(640, 22);
            headlineLabel.TabIndex = 3;
            headlineLabel.Text = "";
            //
            // rolesLabel
            //
            rolesLabel.AutoEllipsis = true;
            rolesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rolesLabel.ForeColor = Color.FromArgb(22, 119, 255);
            rolesLabel.Location = new Point(32, 148);
            rolesLabel.Name = "rolesLabel";
            rolesLabel.Size = new Size(776, 24);
            rolesLabel.TabIndex = 4;
            //
            // sectionTitle
            //
            sectionTitle.AutoSize = true;
            sectionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            sectionTitle.ForeColor = Color.FromArgb(31, 41, 55);
            sectionTitle.Location = new Point(32, 190);
            sectionTitle.Name = "sectionTitle";
            sectionTitle.Size = new Size(163, 21);
            sectionTitle.TabIndex = 5;
            sectionTitle.Text = "Thông tin cá nhân";
            //
            // detailsTable
            //
            detailsTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            detailsTable.AutoScroll = true;
            detailsTable.ColumnCount = 2;
            detailsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            detailsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            detailsTable.Location = new Point(32, 224);
            detailsTable.Name = "detailsTable";
            detailsTable.RowCount = 8;
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsTable.Size = new Size(776, 310);
            detailsTable.TabIndex = 6;
            detailsTable.Controls.Add(CreateValueLabel("Giới thiệu", out bioValue), 1, 0);
            detailsTable.Controls.Add(CreateValueLabel("Địa điểm", out locationValue), 1, 1);
            detailsTable.Controls.Add(CreateValueLabel("Đại từ", out pronounsValue), 1, 2);
            detailsTable.Controls.Add(CreateValueLabel("Ngày sinh", out birthdayValue), 1, 3);
            detailsTable.Controls.Add(CreateValueLabel("Website", out websiteValue), 1, 4);
            detailsTable.Controls.Add(CreateValueLabel("Sở thích", out interestsValue), 1, 5);
            detailsTable.Controls.Add(CreateValueLabel("Giao diện", out themeValue), 1, 6);
            detailsTable.Controls.Add(CreateValueLabel("Màu nhấn", out accentValue), 1, 7);
            detailsTable.Controls.Add(CreateTitleLabel("Giới thiệu"), 0, 0);
            detailsTable.Controls.Add(CreateTitleLabel("Địa điểm"), 0, 1);
            detailsTable.Controls.Add(CreateTitleLabel("Đại từ"), 0, 2);
            detailsTable.Controls.Add(CreateTitleLabel("Ngày sinh"), 0, 3);
            detailsTable.Controls.Add(CreateTitleLabel("Website"), 0, 4);
            detailsTable.Controls.Add(CreateTitleLabel("Sở thích"), 0, 5);
            detailsTable.Controls.Add(CreateTitleLabel("Giao diện"), 0, 6);
            detailsTable.Controls.Add(CreateTitleLabel("Màu nhấn"), 0, 7);
            //
            // Profile
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 251);
            ClientSize = new Size(1000, 780);
            Controls.Add(profileCard);
            Controls.Add(coverPanel);
            Controls.Add(topBar);
            MinimumSize = new Size(800, 650);
            Name = "Profile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hồ sơ cá nhân | The Abstraction";
            topBar.ResumeLayout(false);
            topBar.PerformLayout();
            profileCard.ResumeLayout(false);
            profileCard.PerformLayout();
            avatarPanel.ResumeLayout(false);
            detailsTable.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static Label CreateTitleLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                Padding = new Padding(0, 10, 8, 10),
                Text = text,
                TextAlign = ContentAlignment.TopLeft
            };
        }

        private static Label CreateValueLabel(string title, out Label label)
        {
            label = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(31, 41, 55),
                MaximumSize = new Size(570, 0),
                Padding = new Padding(0, 10, 0, 10),
                Text = "Chưa cập nhật",
                TextAlign = ContentAlignment.TopLeft,
                Name = title.Replace(" ", "") + "Value"
            };
            return label;
        }
    }
}
