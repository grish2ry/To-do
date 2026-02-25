namespace ConsoleApp1.Services
{
    public interface ITaskService
    {
        void CreateTask(string description);
        void DeleteTask(int id);
        void CompleteTask(int id);
        List<TaskItem> ListTasks();
    }
}