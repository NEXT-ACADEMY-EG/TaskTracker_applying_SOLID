using System.Net.Http.Headers;

public class ProjectTask
{
    public int ID { get; set; }
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
}

public interface ITaskRepository
{
    void add(ProjectTask task);
    IEnumerable<ProjectTask> GetAll();
}

/// <summary>
/// This is the Helper to deal with ProjectTask List
/// </summary>
public class InMemoryTaskRepo : ITaskRepository
{
    private List<ProjectTask> _task = new List<ProjectTask>();
    public void add(ProjectTask task)
    {
        _task.Add(task);
    }

    public IEnumerable<ProjectTask> GetAll()
    {
        return _task;
    }
}


public class TaskManager
{
    private readonly ITaskRepository _repo;
    public TaskManager(ITaskRepository repo)
    {
        _repo = repo;
    }

    public void CreateTask(string taskname)
    {
        var newTask = new ProjectTask { 
            ID = _repo.GetAll().Count()+1 ,
            Title = taskname,
            IsCompleted = false
        };

        _repo.add(newTask);

        Console.WriteLine($"Task:{taskname} is added successfully!");
    }

    public void ShowTasks()
    {
        Console.WriteLine("List Tasks:");
        foreach (var task in _repo.GetAll()) {
            // if (task.IsComplete) {Done} else {pending}
            Console.WriteLine($"ID:{task.ID} \t Title:{task.Title} \t {(task.IsCompleted ? "Done" : "pending")}");
        }
    }

    public void MarkDone(int id)
    {
        foreach (var task in _repo.GetAll())
        {
            if (task.ID == id) { task.IsCompleted = true; }
        }
    }
}

class Program
{
    static void Main()
    {
        var repo = new InMemoryTaskRepo();
        var app = new TaskManager(repo);

        app.CreateTask("Learn C#");
        app.CreateTask("Make a new Project in SOLID");

        app.ShowTasks();

        app.MarkDone(2);

        app.ShowTasks();
    }
}
