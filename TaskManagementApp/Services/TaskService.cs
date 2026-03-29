using TaskManagementApp.Models;

namespace TaskManagementApp.Services
{
    public class TaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = new();
        private int _nextId = 1;

        public TaskService()
        {
            _tasks.Add(new TaskItem
            {
                Id = _nextId++,
                Title = "Prepare assignment",
                Description = "Finish the take-home test",
                DueDate = DateTime.Today.AddDays(2),
                CreatedBy = "Admin"
            });

            _tasks.Add(new TaskItem
            {
                Id = _nextId++,
                Title = "Review code",
                Description = "Check validation and UI",
                DueDate= DateTime.Today.AddDays(3),
                CreatedBy = "Admin"
            });
        }

        public List<TaskItem> GetAll()
        { 
            return _tasks;
        }

        public TaskItem? GetById(int id)
        { 
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public void Add(TaskItem task)
        { 
            task.Id = _nextId++;
            _tasks.Add(task);
        }

        public bool Update(TaskItem task)
        {
            var existing = GetById(task.Id);
            if (existing == null)
                return false;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.Status = task.Status;
            existing.DueDate = task.DueDate;
            existing.CreatedBy = task.CreatedBy;

            return true;
        }

        public bool Delete(int id)
        {
            var task = GetById(id);
            if (task == null)
                return false;

            _tasks.Remove(task);
            return true;
        }

    }
}
