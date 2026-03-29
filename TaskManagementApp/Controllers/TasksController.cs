using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Services;
using TaskManagementApp.Models;

namespace TaskManagementApp.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        public IActionResult Index()
        {
            var tasks = _taskService.GetAll();
            return View(tasks);
        }

        [HttpGet]
        public IActionResult Create()
        { 
            return View(new TaskItem());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskItem task)
        {
            if (!Enum.IsDefined(typeof(TaskItemStatus), task.Status))
            {
                ModelState.AddModelError("Status", "Invalid status value.");
            }

            if (!ModelState.IsValid)
            {
                return View(task);
            }

            task.CreatedBy = "Admin";
            _taskService.Add(task);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        { 
            var task = _taskService.GetById(id);

            if (task == null)
            { 
                return NotFound();
            }
            
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TaskItem task)
        {
            if (!Enum.IsDefined(typeof(TaskItemStatus), task.Status))
            {
                ModelState.AddModelError("Status", "Invalid status value.");
            }

            if (!ModelState.IsValid)
            {
                return View(task);
            }

            var updated = _taskService.Update(task);

            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var task = _taskService.GetById(id);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var deleted = _taskService.Delete(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
