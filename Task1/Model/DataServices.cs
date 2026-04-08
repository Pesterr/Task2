using System.Text.Json;

namespace Task1.Model;

public class DataService
{
    private static DataService _instance;
    public static DataService Instance => _instance ??= new DataService();

    private string _projectsFile;
    private string _tasksFile;
    private string _subtasksFile;

    public List<Project> Projects { get; private set; }
    public List<TaskItem> Tasks { get; private set; }
    public List<Subtask> Subtasks { get; private set; }

    private DataService()
    {
        var path = FileSystem.AppDataDirectory;
        _projectsFile = Path.Combine(path, "projects.json");
        _tasksFile = Path.Combine(path, "tasks.json");
        _subtasksFile = Path.Combine(path, "subtasks.json");

        LoadAll();
    }

    private void LoadAll()
    {
        Projects = Load<List<Project>>(_projectsFile);
        Tasks = Load<List<TaskItem>>(_tasksFile);
        Subtasks = Load<List<Subtask>>(_subtasksFile);
    }

    private T Load<T>(string filePath) where T : new()
    {
        try
        {
            if (File.Exists(filePath))
                return JsonSerializer.Deserialize<T>(File.ReadAllText(filePath));
        }
        catch { }
        return new T();
    }

    private void Save<T>(string filePath, T data)
    {
        File.WriteAllText(filePath, JsonSerializer.Serialize(data));
    }

    // Projects
    public List<Project> GetProjects() => Projects.ToList();

    public void AddProject(Project p)
    {
        p.Id = Projects.Count > 0 ? Projects.Max(x => x.Id) + 1 : 1;
        Projects.Add(p);
        Save(_projectsFile, Projects);
    }

    public void UpdateProject(Project p)
    {
        var item = Projects.FirstOrDefault(x => x.Id == p.Id);
        if (item != null)
        {
            item.Name = p.Name;
            item.Priority = p.Priority;
            item.Deadline = p.Deadline;
            Save(_projectsFile, Projects);
        }
    }

    public bool DeleteProject(int id)
    {
        if (Tasks.Any(t => t.ProjectId == id))
            return false;

        Projects.RemoveAll(p => p.Id == id);
        Save(_projectsFile, Projects);
        return true;
    }

    // Tasks
    public List<TaskItem> GetTasks(int projectId)
    {
        return Tasks.Where(t => t.ProjectId == projectId).ToList();
    }

    public void AddTask(TaskItem t)
    {
        t.Id = Tasks.Count > 0 ? Tasks.Max(x => x.Id) + 1 : 1;
        Tasks.Add(t);
        Save(_tasksFile, Tasks);
    }

    public void UpdateTask(TaskItem t)
    {
        var item = Tasks.FirstOrDefault(x => x.Id == t.Id);
        if (item != null)
        {
            item.Title = t.Title;
            item.IsCompleted = t.IsCompleted;
            item.DueDate = t.DueDate;
            Save(_tasksFile, Tasks);
        }
    }

    public bool DeleteTask(int id)
    {
        if (Subtasks.Any(s => s.TaskId == id))
            return false;

        Tasks.RemoveAll(t => t.Id == id);
        Save(_tasksFile, Tasks);
        return true;
    }

    // Subtasks
    public List<Subtask> GetSubtasks(int taskId)
    {
        return Subtasks.Where(s => s.TaskId == taskId).ToList();
    }

    public void AddSubtask(Subtask s)
    {
        s.Id = Subtasks.Count > 0 ? Subtasks.Max(x => x.Id) + 1 : 1;
        Subtasks.Add(s);
        Save(_subtasksFile, Subtasks);
    }

    public void UpdateSubtask(Subtask s)
    {
        var item = Subtasks.FirstOrDefault(x => x.Id == s.Id);
        if (item != null)
        {
            item.Name = s.Name;
            item.IsDone = s.IsDone;
            Save(_subtasksFile, Subtasks);
        }
    }

    public void DeleteSubtask(int id)
    {
        Subtasks.RemoveAll(s => s.Id == id);
        Save(_subtasksFile, Subtasks);
    }
}