using TheAbstraction.DTO;

namespace TheAbstraction.GUI
{
    public partial class Profile : Form
    {
        public Profile() : this(new UserProfile())
        {
        }

        public Profile(UserProfile user)
        {
            ArgumentNullException.ThrowIfNull(user);
            InitializeComponent();
            BindProfile(user);
        }

        private void BindProfile(UserProfile user)
        {
            var displayName = FirstValue(user.FullName, FirstValue(user.UserName, "Người dùng"));
            nameLabel.Text = displayName;
            avatarInitials.Text = GetInitials(displayName);
            userNameLabel.Text = $"@{FirstValue(user.UserName, "username")}  •  ID: {FirstValue(user.UserId, "—")}";
            headlineLabel.Text = user.Headline ?? string.Empty;
            rolesLabel.Text = user.Roles is { Count: > 0 }
                ? "  " + string.Join("     •     ", user.Roles)
                : string.Empty;

            bioValue.Text = ValueOrFallback(user.Bio);
            locationValue.Text = ValueOrFallback(user.Location);
            pronounsValue.Text = ValueOrFallback(user.Pronouns);
            birthdayValue.Text = user.DateOfBirth?.ToString("dd/MM/yyyy") ?? "Chưa cập nhật";
            websiteValue.Text = ValueOrFallback(user.WebsiteUrl);
            interestsValue.Text = user.Interests is { Count: > 0 }
                ? string.Join(", ", user.Interests)
                : "Chưa cập nhật";
            themeValue.Text = ValueOrFallback(user.Theme);
            accentValue.Text = ValueOrFallback(user.AccentColor);
        }

        private static string FirstValue(string? value, string fallback) =>
            string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

        private static string ValueOrFallback(string? value) =>
            string.IsNullOrWhiteSpace(value) ? "Chưa cập nhật" : value.Trim();

        private static string GetInitials(string name)
        {
            var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (words.Length == 0)
                return "U";
            if (words.Length == 1)
                return words[0][..Math.Min(1, words[0].Length)].ToUpperInvariant();
            return string.Concat(words[0][0], words[^1][0]).ToUpperInvariant();
        }
    }
}


