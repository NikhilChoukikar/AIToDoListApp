using AIToDoList.Services;
using AIToDoListApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIToDoListApp.Controllers
{
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly LocalAIService _aiService;
        public TaskController(ApplicationDbContext context)
        {
            _context = context;
            _aiService = new LocalAIService();
        }
        public async Task<IActionResult> Index()
        {
            var tasks = await _context.TodoTasks
         .OrderBy(t => t.DueDate) // same date grouped
         .ThenBy(t => t.Priority == "High" ? 0 :
                       t.Priority == "Medium" ? 1 : 2)
         .ToListAsync();
            return View(tasks);
        }
        // GET: Task/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoTask todoTask)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    todoTask.Priority = await _aiService.GetPriorityAsync(todoTask);
                }
                catch
                {
                    todoTask.Priority = "Medium";
                }

                _context.TodoTasks.Add(todoTask);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(todoTask);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var todoTask = await _context.TodoTasks
                .FirstOrDefaultAsync(m => m.Id == id);

            if (todoTask == null)
                return NotFound();

            return View(todoTask);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var todoTask = await _context.TodoTasks.FindAsync(id);

            if (todoTask != null)
            {
                _context.TodoTasks.Remove(todoTask);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Task/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var task = await _context.TodoTasks.FindAsync(id);
            if (task == null) return NotFound();

            return View(task);
        }

        // POST: Task/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoTask todoTask)
        {
            if (id != todoTask.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // 🔥 Recalculate priority when editing
                    todoTask.Priority = await _aiService.GetPriorityAsync(todoTask);

                    _context.Update(todoTask);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }

            return View(todoTask);
        }
    }
}