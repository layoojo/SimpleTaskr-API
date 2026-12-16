
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTaskr.Models;
using SimpleTaskr.Data;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;

namespace SimpleTaskr.ControllersWithViews

{
    [ApiController]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.User)]
    [Route("[controller]")]
    public class TaskController : Controller
    {

        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

        private IQueryable<TaskItem> AccessibleTasks() => User.IsInRole(UserRoles.Admin)
            ? _context.Tasks
            : _context.Tasks.Where(task => task.UserId == CurrentUserId);

        // GET: /Tasks
        [HttpGet("/Tasks")]
        public async Task<IActionResult> GetAllTasks()
        {
            return Ok(await AccessibleTasks().AsNoTracking().ToListAsync());
        }


        // GET: /Tasks/complete
        [HttpGet("/Tasks/completed")]
        public async Task<IActionResult> GetCompletedTasks()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_context.Tasks == null)
            {
                return NotFound();
            }

            return Ok(await AccessibleTasks().AsNoTracking().Where(t => t.IsCompleted).ToListAsync());
        }

        // GET: Tasks/id
        [HttpGet("/Tasks/{id:int}")]
        [HttpGet("/Tasks{id}")]
        public async Task<IActionResult> GetTaskByID(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskitem = await AccessibleTasks().AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (taskitem == null)
            {
                return NotFound();
            }

            return Ok(taskitem);
        }

        // POST: Tasks/Post
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost("/Tasks")]
        public async Task<IActionResult> CreateTask(CreateTaskRequest request)
        {
            var userId = request.UserId.GetValueOrDefault();
            if (userId == 0) userId = CurrentUserId;
            if (!User.IsInRole(UserRoles.Admin) && userId != CurrentUserId) return Forbid();
            if (!await _context.Users.AnyAsync(user => user.Id == userId))
                return BadRequest(new { message = "The task owner does not exist." });

            var taskitem = new TaskItem
            {
                Title = request.Title, Description = request.Description,
                IsCompleted = request.IsCompleted, UserId = userId
            };
            _context.Tasks.Add(taskitem);
            await _context.SaveChangesAsync();
            return Ok(taskitem);
        }

        // Patch: Task
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPatch("/Tasks/{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskRequest request)
        {
            if (request.Id.HasValue && request.Id != id)
                return BadRequest(new { message = "The task ID does not match the route." });

            var taskitem = await AccessibleTasks().FirstOrDefaultAsync(task => task.Id == id);
            if (taskitem == null) return NotFound();

            if (request.Title != null) taskitem.Title = request.Title;
            if (request.Description != null) taskitem.Description = request.Description;
            if (request.IsCompleted.HasValue) taskitem.IsCompleted = request.IsCompleted.Value;
            await _context.SaveChangesAsync();
            return Ok(taskitem);
        }

        // DELETE: Tasks/Delete/5
        [HttpDelete("/Tasks/{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taskitem = await AccessibleTasks()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (taskitem == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(taskitem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //PATCH: Tasks/Assign User to Task
        [HttpPut("/Tasks/{taskId}/assign/{userId}")]
        public async Task<IActionResult> AssignUserToTask(int taskId, int userId)
        {
            var taskitem = await AccessibleTasks().FirstOrDefaultAsync(task => task.Id == taskId);
            var useritem = await _context.Users.FindAsync(userId);

            if (taskitem == null || useritem == null)
            {
                return NotFound();
            }

            taskitem.Assignee = useritem;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
