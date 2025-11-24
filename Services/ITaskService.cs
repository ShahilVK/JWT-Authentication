public interface ITaskService
{
    List<TaskItem> GetAll();
    TaskItem Get(int id);
    TaskItem Create(TaskItem task);
    TaskItem Update(TaskItem task);
    bool Delete(int id);
}
