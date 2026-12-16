
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTaskr.Models;
using SimpleTaskr.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("[controller]")]
public class UsersController : Controller
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Users
    [HttpGet("/Users")]
    public async Task<IActionResult> GetAllUsers()    
    {
        return Ok(await _context.Users.ToListAsync());
    }

    // GET: /Users/id
    [HttpGet("/Users/{id}")]
    public async Task<IActionResult> GetUser(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var useritem = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);
        if (useritem == null)
        {
            return NotFound();
        }

        return Ok(useritem);
    }

    [HttpGet("/Users/Tasks")]
    public async Task<IActionResult> GetUserTaskList(int? id)
    {
        return Ok(await _context.Tasks.Where(t => t.UserId == id).ToListAsync());
    }

    // Delete: /Users/Delete/5
    [HttpDelete("/Users/{id}")]
    public async Task<IActionResult> DeleteUser(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var useritem = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);
        if (useritem == null)
        {
            return NotFound();
        }

        _context.Users.Remove(useritem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool UserItemExists(int? id)
    {
        return _context.Users.Any(e => e.Id == id);
    }
}
