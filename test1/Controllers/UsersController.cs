using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test1.Models; 

namespace test1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly DadlagContext _context;

        public UsersController(DadlagContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.UserId,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.UserName,
                    u.IsActive,
                    u.CreatedDate,
                    u.LastLogin,
                    department = new
                    {
                        depId = u.DepId,
                        depName = u.Dep != null ? u.Dep.DepName : null,
                        description = u.Dep != null ? u.Dep.Description : null
                    },
                    position = new
                    {
                        posId = u.PosId,
                        positionName = u.Pos != null ? u.Pos.PositionName : null,
                        description = u.Pos != null ? u.Pos.Description : null
                    }
                })
                .ToListAsync();

            return Ok(users);
        }


        [HttpPost]
        public async Task<ActionResult<object>> PostUser(User user)
        {
            user.Dep = null;
            user.Pos = null;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.UserId }, new
            {
                user.UserId,
                user.FirstName,
                user.LastName,
                user.Email,
                user.UserName,
                user.IsActive,
                user.CreatedDate,
                department = new
                {
                    depId = user.DepId,
                    depName = _context.Departments.Where(d => d.DepId == user.DepId).Select(d => d.DepName).FirstOrDefault()
                },
                position = new
                {
                    posId = user.PosId,
                    positionName = _context.Positions.Where(p => p.PosId == user.PosId).Select(p => p.PositionName).FirstOrDefault()
                }
            });
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Dep)
                .Include(u => u.Pos)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
                return NotFound();

            return new
            {
                user.UserId,
                user.FirstName,
                user.LastName,
                user.Email,
                user.UserName,
                user.IsActive,
                user.CreatedDate,
                department = new
                {
                    depId = user.DepId,
                    depName = user.Dep?.DepName
                },
                position = new
                {
                    posId = user.PosId,
                    positionName = user.Pos?.PositionName
                }
            };
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User updatedUser)
        {
            if (id != updatedUser.UserId)
                return BadRequest();

            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
                return NotFound();

            existingUser.FirstName = updatedUser.FirstName;
            existingUser.LastName = updatedUser.LastName;
            existingUser.Email = updatedUser.Email;
            existingUser.UserName = updatedUser.UserName;
            existingUser.DepId = updatedUser.DepId;
            existingUser.PosId = updatedUser.PosId;
            existingUser.IsActive = updatedUser.IsActive;

            if (updatedUser.PasswordHash != null && updatedUser.PasswordHash.Length > 0)
            {
                existingUser.PasswordHash = updatedUser.PasswordHash;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Users.Any(e => e.UserId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}