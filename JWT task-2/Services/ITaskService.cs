using JWT_task_2.Models;

namespace JWT_task_2.Services
{
    public interface ITaskService
    {
        List<TaskItem> GetAll();

        TaskItem Add(TaskItem task);

        TaskItem? Update(int id, TaskItem task);

        bool Delete(int id);
    }
}