using JWT_task_2.Models;

namespace JWT_task_2.Services
{
    public class TaskService : ITaskService
    {
        private static List<TaskItem> tasks = new();

        public List<TaskItem> GetAll()
        {
            return tasks;
        }

        public TaskItem Add(TaskItem task)
        {
            task.Id = tasks.Count + 1;
            tasks.Add(task);

            return task;
        }

        public TaskItem? Update(int id, TaskItem task)
        {
            var existingTask = tasks.FirstOrDefault(t => t.Id == id);

            if (existingTask == null)
                return null;

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;

            return existingTask;
        }

        public bool Delete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return false;

            tasks.Remove(task);

            return true;
        }
    }
}