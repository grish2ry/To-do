namespace ConsoleApp1.Repositories
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private List<TaskItem> _tasks;

        public InMemoryTaskRepository()
        {
            _tasks = new List<TaskItem>();
        }

        public void AddTask(TaskItem task)
        {
            _tasks.Add(task);
        }

        public void RemoveTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
            else
            {
                throw new Exception("Задача не найдена.");
            }
        }
        public void UpdateTask(TaskItem task)
        {
            var existingTask = GetTaskById(task.Id);
            if(existingTask != null)
            {
                existingTask.Description = task.Description;
                existingTask.IsCompleted = task.IsCompleted;
            }
            else
            {
                throw new Exception("Задача не найдена.");
            }
        }

        public List<TaskItem> GetAllTasks()
        {
            return _tasks;
        }

        public TaskItem GetTaskById(int id) => _tasks.FirstOrDefault(t => t.Id == id);
    }
}