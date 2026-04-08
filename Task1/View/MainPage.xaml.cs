using Task1.Model;
namespace Task1.View;

public partial class MainPage : ContentPage
{
    private DataService _db = DataService.Instance;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UserInfoControl.UpdateUserInfo();
        StatsControl.UpdateStats();
        LoadRecentProjects();
    }

    private void LoadRecentProjects()
    {
        var projects = _db.GetProjects().Take(5).ToList();
        RecentProjectsView.ItemsSource = projects;
    }

    private async void OnNewProjectClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ProjectsPage");
    }

    private async void OnNewTaskClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AllTasksPage");
    }

    private async void OnReportsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Отчеты", "Функция в разработке", "OK");
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("profile");
    }
}