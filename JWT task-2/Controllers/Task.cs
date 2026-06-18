using JWT_task_2.Models;
using JWT_task_2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT_task_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET - Admin & User
        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_taskService.GetAll());
        }

        // POST - Admin & User
        [Authorize(Roles = "Admin,User")]
        [HttpPost]
        public IActionResult Add(TaskItem task)
        {
            return Ok(_taskService.Add(task));
        }

        // PUT - Admin Only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult Update(int id, TaskItem task)
        {
            var updatedTask = _taskService.Update(id, task);

            if (updatedTask == null)
                return NotFound(new
                {
                    Message = "Task Not Found"
                });

            return Ok(updatedTask);
        }

        // DELETE - Admin Only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _taskService.Delete(id);

            if (!deleted)
                return NotFound(new
                {
                    Message = "Task Not Found"
                });

            return Ok(new
            {
                Message = "Task Deleted Successfully"
            });
        }
    }
}