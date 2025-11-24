public class TaskService : ITaskService
{
    private readonly List<TaskItem> tasks = new();

    public List<TaskItem> GetAll() => tasks;

    public TaskItem Get(int id) => tasks.FirstOrDefault(t => t.Id == id);

    public TaskItem Create(TaskItem task)
    {
        task.Id = tasks.Count + 1;
        tasks.Add(task);
        return task;
    }

    public TaskItem Update(TaskItem task)
    {
        var existing = tasks.FirstOrDefault(t => t.Id == task.Id);
        if (existing == null) return null;

        existing.Title = task.Title;
        existing.Description = task.Description;
        existing.Status = task.Status;

        return existing;
    }

    public bool Delete(int id)
    {
        var existing = tasks.FirstOrDefault(t => t.Id == id);
        if (existing == null) return false;

        tasks.Remove(existing);
        return true;
    }
}
