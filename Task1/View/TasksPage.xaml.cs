using System.Collections.ObjectModel;
using Task1.Model;

namespace Task1.View;

public partial class TasksPage : ContentPage
{
    private DataService _db = DataService.Instance;
    private int _projectId;
    private string _projectName;
    private ObservableCollection<TaskItem> _tasks;

    public TasksPage(int projectId, string projectName)
    {
        InitializeComponent();
        _projectId = projectId;
        _projectName = projectName;
        ProjectTitleLabel.Text = $"Проект: {projectName}";

        _tasks = new ObservableCollection<TaskItem>();
        TasksCollectionView.ItemsSource = _tasks;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTasks();
    }

    private void LoadTasks()
    {
        _tasks.Clear();
        foreach (var task in _db.GetTasks(_projectId))
        {
            _tasks.Add(task);
        }
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        string title = await DisplayPromptAsync(
            "Новая задача",
            "Название задачи:",
            "Создать",
            "Отмена",
            placeholder: "Например: Разработать дизайн");

        if (string.IsNullOrWhiteSpace(title)) return;

        string dateStr = await DisplayPromptAsync(
            "Срок выполнения",
            "Введите дату (ДД.ММ.ГГГГ):",
            "Сохранить",
            "Пропустить",
            placeholder: DateTime.Now.AddDays(3).ToString("dd.MM.yyyy"));

        DateTime dueDate = DateTime.Now.AddDays(3);
        if (!string.IsNullOrWhiteSpace(dateStr))
        {
            DateTime.TryParse(dateStr, out dueDate);
        }

        var task = new TaskItem
        {
            ProjectId = _projectId,
            Title = title,
            DueDate = dueDate,
            IsCompleted = false
        };

        _db.AddTask(task);
        _tasks.Add(task);
    }

    private async void OnSubtasksClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var task = btn.CommandParameter as TaskItem;

        await Navigation.PushAsync(new SubtasksPage(task.Id, task.Title));
    }

    private async void OnEditTaskClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var task = btn.CommandParameter as TaskItem;

        string action = await DisplayActionSheet(
            "Редактирование задачи",
            "Отмена",
            null,
            "Название",
            "Срок выполнения");

        if (action == "Название")
        {
            string newTitle = await DisplayPromptAsync(
                "Изменить название",
                "Введите новое название:",
                initialValue: task.Title);

            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                task.Title = newTitle;
                _db.UpdateTask(task);

                var index = _tasks.IndexOf(task);
                if (index >= 0)
                {
                    _tasks[index] = task;
                }
            }
        }
        else if (action == "Срок выполнения")
        {
            string newDate = await DisplayPromptAsync(
                "Изменить срок",
                "Введите дату (ДД.ММ.ГГГГ):",
                initialValue: task.DueDate.ToString("dd.MM.yyyy"));

            if (DateTime.TryParse(newDate, out DateTime date))
            {
                task.DueDate = date;
                _db.UpdateTask(task);

                var index = _tasks.IndexOf(task);
                if (index >= 0)
                {
                    _tasks[index] = task;
                }
            }
        }
    }

    private async void OnDeleteTaskClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var task = btn.CommandParameter as TaskItem;

        bool confirm = await DisplayAlert(
            "Удалить",
            $"Удалить задачу '{task.Title}'?\nВсе подзадачи будут удалены!",
            "Да, удалить",
            "Отмена");

        if (confirm)
        {
            bool deleted = _db.DeleteTask(task.Id);
            if (!deleted)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Нельзя удалить задачу, в которой есть подзадачи!\nСначала удалите все подзадачи.",
                    "OK");
            }
            else
            {
                _tasks.Remove(task);
            }
        }
    }

    private void OnTaskCompleted(object sender, CheckedChangedEventArgs e)
    {
        var checkBox = sender as CheckBox;
        var task = checkBox.BindingContext as TaskItem;

        if (task != null)
        {
            task.IsCompleted = e.Value;
            _db.UpdateTask(task);
        }
    }
}