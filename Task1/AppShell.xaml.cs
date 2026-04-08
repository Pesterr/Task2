using Task1.Model;
using Task1.View;

namespace Task1;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("tasks", typeof(TasksPage));
        Routing.RegisterRoute("subtasks", typeof(SubtasksPage));
        Routing.RegisterRoute("profile", typeof(ProfilePage));

        UpdateFlyoutHeader();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateFlyoutHeader();
    }

    private void UpdateFlyoutHeader()
    {
        var user = UserService.Instance.CurrentUser;
        if (user != null)
        {
            FlyoutUsernameLabel.Text = user.Username;

            if (!string.IsNullOrEmpty(user.AvatarPath) && File.Exists(user.AvatarPath))
            {
                FlyoutAvatarImage.Source = ImageSource.FromFile(user.AvatarPath);
            }
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Выход", "Вы уверены что хотите выйти?", "Да", "Нет");
        if (confirm)
        {
            UserService.Instance.Logout();
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await DisplayAlert("О программе",
            "Планировщик задач v2.0\n\n© 2024 Все права защищены",
            "OK");
    }
}