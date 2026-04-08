using Task1.Model;


namespace Task1.View;

public partial class SubtasksPage : ContentPage
{
    private DataService _db = DataService.Instance;
    private int _taskId;
    private string _taskTitle;

    public SubtasksPage(int taskId, string taskTitle)
    {
        InitializeComponent();
        _taskId = taskId;
        _taskTitle = taskTitle;
        Title = $"Подзадачи: {taskTitle}";
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadSubtasks();
    }

    private void LoadSubtasks()
    {
        var subtasks = _db.GetSubtasks(_taskId);
        SubtasksCarouselView.ItemsSource = null;
        SubtasksCarouselView.ItemsSource = subtasks;
    }

    private Subtask GetCurrentSubtask()
    {
        return SubtasksCarouselView.CurrentItem as Subtask;
    }

    private async void OnAddSubtaskClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Новая подзадача", "Название:");
        if (string.IsNullOrWhiteSpace(name)) return;

        var subtask = new Subtask
        {
            TaskId = _taskId,
            Name = name,
            IsDone = false
        };

        _db.AddSubtask(subtask);
        LoadSubtasks();
    }

    private async void OnEditSubtaskClicked(object sender, EventArgs e)
    {
        var subtask = GetCurrentSubtask();
        if (subtask == null)
        {
            await DisplayAlert("Внимание", "Нет подзадач для редактирования", "OK");
            return;
        }

        string newName = await DisplayPromptAsync("Изменить", "Название:",
            initialValue: subtask.Name);
        if (string.IsNullOrWhiteSpace(newName)) return;

        subtask.Name = newName;
        _db.UpdateSubtask(subtask);
        LoadSubtasks();
    }

    private async void OnDeleteSubtaskClicked(object sender, EventArgs e)
    {
        var subtask = GetCurrentSubtask();
        if (subtask == null)
        {
            await DisplayAlert("Внимание", "Нет подзадач для удаления", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Удалить",
            $"Удалить '{subtask.Name}'?", "Да", "Нет");

        if (confirm)
        {
            _db.DeleteSubtask(subtask.Id);
            LoadSubtasks();
        }
    }

    private void OnMarkDoneClicked(object sender, EventArgs e)
    {
        var subtask = GetCurrentSubtask();
        if (subtask != null)
        {
            subtask.IsDone = !subtask.IsDone;
            _db.UpdateSubtask(subtask);
            LoadSubtasks();
        }
    }
}