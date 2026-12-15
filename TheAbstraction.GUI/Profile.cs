using TheAbstraction.DTO;

namespace TheAbstraction.Views;

public sealed class Profile : Form
{
    public Profile(UserProfile user)
    {
        Text = "Hồ sơ người dùng | The Abstraction";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(780, 680);
        MinimumSize = new Size(640, 500);
        BackColor = Color.FromArgb(243, 246, 251);

        var heading = new Label
        {
            Text = string.IsNullOrWhiteSpace(user.FullName) ? "Hồ sơ của bạn" : user.FullName,
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            AutoSize = true,
            Location = new Point(34, 24)
        };
        Controls.Add(heading);

        var subtitle = new Label
        {
            Text = $"@{user.UserName ?? ""}  ·  ID: {user.UserId ?? "Chưa có"}",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true,
            Location = new Point(38, 70)
        };
        Controls.Add(subtitle);

        var card = new Panel
        {
            BackColor = Color.White,
            Location = new Point(30, 110),
            Size = new Size(700, 520),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Padding = new Padding(22)
        };
        Controls.Add(card);

        var details = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            AutoScroll = true,
            Padding = new Padding(8)
        };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        card.Controls.Add(details);

        var row = 0;
        AddRow(details, ref row, "Tiêu đề", user.Headline);
        AddRow(details, ref row, "Giới thiệu", user.Bio, multiline: true);
        AddRow(details, ref row, "Địa điểm", user.Location);
        AddRow(details, ref row, "Đại từ", user.Pronouns);
        AddRow(details, ref row, "Ngày sinh", user.DateOfBirth?.ToString("dd/MM/yyyy"));
        AddRow(details, ref row, "Website", user.WebsiteUrl);
        AddRow(details, ref row, "Ảnh đại diện", user.AvatarUrl);
        AddRow(details, ref row, "Ảnh bìa", user.CoverImageUrl);
        AddRow(details, ref row, "Giao diện", user.Theme);
        AddRow(details, ref row, "Màu nhấn", user.AccentColor);
        AddRow(details, ref row, "Sở thích", user.Interests is { Count: > 0 } ? string.Join(", ", user.Interests) : null, multiline: true);
        AddRow(details, ref row, "Vai trò", user.Roles is { Count: > 0 } ? string.Join(", ", user.Roles) : null);
    }

    private static void AddRow(TableLayoutPanel table, ref int row, string title, string? value, bool multiline = false)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            Padding = new Padding(0, 8, 0, 8),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(75, 85, 99),
            AutoSize = true
        }, 0, row);

        table.Controls.Add(new Label
        {
            Text = string.IsNullOrWhiteSpace(value) ? "Chưa cập nhật" : value,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            Padding = new Padding(0, 8, 0, 8),
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(31, 41, 55),
            AutoSize = true,
            MaximumSize = multiline ? new Size(480, 0) : Size.Empty
        }, 1, row);
        row++;
    }
}
