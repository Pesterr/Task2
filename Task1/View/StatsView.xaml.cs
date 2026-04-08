using Task1.Model;

namespace Task1.View;

public partial class StatsView : ContentView
{
    private DataService _db = DataService.Instance;

    public StatsView()
    {
        InitializeComponent();
    }

    public void UpdateStats()
    {
        ProjectsCountLabel.Text = _db.Projects.Count.ToString();
        TasksCountLabel.Text = _db.Tasks.Count.ToString();
        SubtasksCountLabel.Text = _db.Subtasks.Count.ToString();
    }
}