namespace ConsoleApp1.Repositories
{
    public interface ITaskRepository
    {
        void AddTask(TaskItem task);
        void RemoveTask(int id);
        void UpdateTask(TaskItem task);
        List<TaskItem> GetAllTasks();
        TaskItem GetTaskById(int id);

    }

}