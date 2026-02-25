

namespace ConsoleApp1.Repositories
{
    
    public class FileTaskRepository : ITaskRepository
    {
        private readonly string _filePath = "tasks.txt";
        private List<TaskItem> _tasks;

        public FileTaskRepository()
        {
            _tasks = new List<TaskItem>();
            LoadFromFile();
        }

        public void AddTask(TaskItem task)
        {
            _tasks.Add(task);
            SaveToFile();
        }

        public void RemoveTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                _tasks.Remove(task);
                SaveToFile();
            }
            else
            {
                throw new Exception("Задача не найдена.");
            }
        }

        public void UpdateTask(TaskItem task)
        {
            var existingTask = GetTaskById(task.Id);
            if (existingTask != null)
            {
                existingTask.Description = task.Description;
                existingTask.IsCompleted = task.IsCompleted;
                SaveToFile();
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

        public TaskItem GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        private void LoadFromFile()
        {
            if (File.Exists(_filePath))
            {
                var lines = File.ReadAllLines(_filePath);
                _tasks = lines.Select(line =>
                {
                    var parts = line.Split('|');
                    return new TaskItem
                    {
                        Id = int.Parse(parts[0]),
                        Description = parts[1],
                        IsCompleted = bool.Parse(parts[2])
                    };
                }).ToList();
            }
        }

        private void SaveToFile()
        {
            var lines = _tasks.Select(t => $"{t.Id}|{t.Description}|{t.IsCompleted}");
            File.WriteAllLines(_filePath, lines);
        }
    }



}
