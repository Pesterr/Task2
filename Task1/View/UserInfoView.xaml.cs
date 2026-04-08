using Task1.Model;

namespace Task1.View;

public partial class UserInfoView : ContentView
{
    public UserInfoView()
    {
        InitializeComponent();
        UpdateUserInfo();
    }

    public void UpdateUserInfo()
    {
        var user = UserService.Instance.CurrentUser;
        if (user != null)
        {
            UsernameLabel.Text = user.Username;
            EmailLabel.Text = user.Email;

            if (!string.IsNullOrEmpty(user.AvatarPath) && File.Exists(user.AvatarPath))
            {
                AvatarImage.Source = ImageSource.FromFile(user.AvatarPath);
            }
        }
    }
}