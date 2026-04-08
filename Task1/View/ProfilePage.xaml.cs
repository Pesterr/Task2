using Task1.Model;
namespace Task1.View;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UserInfoControl.UpdateUserInfo();
    }

    private async void OnChangeAvatarClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите аватар",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(result.FileName)}";
                var localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                using (var sourceStream = await result.OpenReadAsync())
                using (var destStream = File.Create(localPath))
                {
                    await sourceStream.CopyToAsync(destStream);
                }

                var user = UserService.Instance.CurrentUser;
                UserService.Instance.UpdateAvatar(user.Id, localPath);

                UserInfoControl.UpdateUserInfo();
                await DisplayAlert("Успешно", "Аватар обновлен!", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Редактирование", "Функция в разработке", "OK");
    }

    private async void OnManageFilesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new FileManagerPage());
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Выход", "Вы уверены?", "Да", "Нет");
        if (confirm)
        {
            UserService.Instance.Logout();
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }
}