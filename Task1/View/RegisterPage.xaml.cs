using Task1.Model;
namespace Task1.View;

public partial class RegisterPage : ContentPage
{
    private string _selectedAvatarPath;

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnPickAvatarClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите изображение",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                // Копируем файл в папку приложения
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(result.FileName)}";
                var localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                using (var sourceStream = await result.OpenReadAsync())
                using (var destStream = File.Create(localPath))
                {
                    await sourceStream.CopyToAsync(destStream);
                }

                _selectedAvatarPath = localPath;
                AvatarPreview.Source = ImageSource.FromFile(localPath);
                AvatarPreview.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить фото: {ex.Message}", "OK");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text?.Trim();
        string email = EmailEntry.Text?.Trim();
        string password = PasswordEntry.Text;
        string confirmPassword = ConfirmPasswordEntry.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Ошибка", "Заполните все обязательные поля", "OK");
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlert("Ошибка", "Пароли не совпадают", "OK");
            return;
        }

        if (!email.Contains("@") || !email.Contains("."))
        {
            await DisplayAlert("Ошибка", "Введите корректный email", "OK");
            return;
        }

        if (UserService.Instance.Register(username, password, email))
        {
            if (!string.IsNullOrEmpty(_selectedAvatarPath))
            {
                var user = UserService.Instance.CurrentUser;
                if (user == null)
                {
                    UserService.Instance.Login(username, password);
                    user = UserService.Instance.CurrentUser;
                }
                UserService.Instance.UpdateAvatar(user.Id, _selectedAvatarPath);
            }

            await DisplayAlert("Успешно", "Регистрация завершена!", "OK");
            Application.Current.MainPage = new AppShell();
        }
        else
        {
            await DisplayAlert("Ошибка", "Пользователь с таким логином уже существует", "OK");
        }
    }

    private async void OnLoginTapped(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}