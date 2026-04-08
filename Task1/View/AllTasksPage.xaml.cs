using System.Collections.ObjectModel;
using Task1.Model;

namespace Task1.View;

public partial class AllTasksPage : ContentPage
{
    private DataService _db = DataService.Instance;
    private ObservableCollection<TaskItem> _tasks;

    public AllTasksPage()
    {
        InitializeComponent();
        _tasks = new ObservableCollection<TaskItem>();
        TasksCollectionView.ItemsSource = _tasks;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTasks();
        StatsControl.UpdateStats();
    }

    private void LoadTasks()
    {
        _tasks.Clear();
        foreach (var task in _db.Tasks)
        {
            _tasks.Add(task);
        }
    }

    private async void OnTaskSelected(object sender, SelectionChangedEventArgs e)
    {
        var task = e.CurrentSelection.FirstOrDefault() as TaskItem;
        if (task != null)
        {
            var project = _db.Projects.FirstOrDefault(p => p.Id == task.ProjectId);

            var navigationParameter = new ShellNavigationQueryParameters
            {
                { "ProjectId", task.ProjectId },
                { "ProjectName", project?.Name ?? "Проект" }
            };

            await Shell.Current.GoToAsync("tasks", navigationParameter);
            TasksCollectionView.SelectedItem = null;
        }
    }
}