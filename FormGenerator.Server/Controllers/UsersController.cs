using FormGenerator.Server.Data;
using FormGenerator.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormGenerator.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<AppUser>>> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ToListAsync();

            // Clear passwords before sending to client
            foreach (var user in users)
            {
                user.Password = string.Empty;
            }

            return users;
        }

        [HttpGet("roles")]
        public async Task<ActionResult<List<AppRole>>> GetRoles()
        {
            return await _context.Roles.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<AppUser>> CreateUser(AppUser user)
        {
            if (!string.IsNullOrEmpty(user.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            user.Password = string.Empty; // Don't return the hashed password
            return CreatedAtAction(nameof(GetUsers), new { }, user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, AppUser user)
        {
            if (id != user.Id) return BadRequest();

            var existingUser = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (existingUser == null) return NotFound();

            // If a new password is provided, hash it.
            // If it's empty, keep the existing one.
            if (!string.IsNullOrEmpty(user.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }
            else
            {
                user.Password = existingUser.Password;
            }

            _context.Entry(existingUser).CurrentValues.SetValues(user);

            // Update Roles
            _context.UserRoles.RemoveRange(existingUser.UserRoles);
            existingUser.UserRoles = user.UserRoles.Select(ur => new AppUserRole 
            { 
                UserId = id, 
                RoleId = ur.RoleId 
            }).ToList();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.IsDeleted = true;
            user.DeletedDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
