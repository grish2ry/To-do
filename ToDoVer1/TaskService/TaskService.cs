


namespace ConsoleApp1.Services
{
    
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private int _currentId;

        public TaskService(ITaskRepository repository)
        {
            //Зависимости создаются внутри конструктора 
            _repository = repository;
            _currentId = _repository.GetAllTasks().Any() ? _repository.GetAllTasks().Max(t => t.Id) : 0;
        }

        public void CreateTask(string description)
        {
            var task = new TaskItem
            {
                Id = ++_currentId,
                Description = description,
                IsCompleted = false
            };
            _repository.AddTask(task);
        }

        public void DeleteTask(int id)
        {
            _repository.RemoveTask(id);
        }

        public void CompleteTask(int id)
        {
            var task = _repository.GetTaskById(id);
            if (task != null)
            {
                task.IsCompleted = true;
                _repository.UpdateTask(task);
            }
            else
            {
                throw new Exception("Задача не найдена.");
            }
        }

        public List<TaskItem> ListTasks()
        {
            return _repository.GetAllTasks();
        }
    }



}
