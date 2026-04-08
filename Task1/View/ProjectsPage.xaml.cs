using Task1.Model;


namespace Task1.View;

public partial class ProjectsPage : ContentPage
{
    private DataService _db = DataService.Instance;

    public ProjectsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadProjects();
    }

    private void LoadProjects()
    {
        ProjectsCollectionView.ItemsSource = null;
        ProjectsCollectionView.ItemsSource = _db.GetProjects();
    }

    private async void OnAddProjectClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Новый проект", "Название проекта:");
        if (string.IsNullOrWhiteSpace(name)) return;

        string priority = await DisplayActionSheet("Приоритет", "Отмена", null,
            "Срочно", "Нормально", "Не срочно");

        if (priority == "Отмена" || priority == null) return;

        var project = new Project
        {
            Name = name,
            Priority = priority,
            Deadline = DateTime.Now.AddDays(7)
        };

        _db.AddProject(project);

        LoadProjects();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var project = btn.CommandParameter as Project;

        string newName = await DisplayPromptAsync("Изменить", "Название:",
            initialValue: project.Name);

        if (!string.IsNullOrWhiteSpace(newName))
        {
            project.Name = newName;
            _db.UpdateProject(project);

            LoadProjects();
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var project = btn.CommandParameter as Project;

        bool confirm = await DisplayAlert("Удалить",
            $"Удалить проект '{project.Name}'?", "Да", "Нет");

        if (confirm)
        {
            bool deleted = _db.DeleteProject(project.Id);
            if (!deleted)
                await DisplayAlert("Ошибка", "Нельзя удалить проект с задачами!", "OK");
            else
            {
                LoadProjects();
            }
        }
    }

    private async void OnViewTasksClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var project = btn.CommandParameter as Project;

        await Navigation.PushAsync(new TasksPage(project.Id, project.Name));
    }

    private async void OnProjectSelected(object sender, SelectionChangedEventArgs e)
    {
        var project = e.CurrentSelection.FirstOrDefault() as Project;
        if (project != null)
        {
            await Navigation.PushAsync(new TasksPage(project.Id, project.Name));
            ProjectsCollectionView.SelectedItem = null;
        }
    }
}