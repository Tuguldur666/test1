using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test1.Models;

namespace test1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionsController : ControllerBase
    {
        private readonly DadlagContext _context;

        public PositionsController(DadlagContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Position>>> GetPositions()
        {
            return await _context.Positions
                .Include(p => p.Dep) 
                .Select(p => new Position  
                {
                    PosId = p.PosId,
                    DepId = p.DepId,
                    PositionName = p.PositionName,
                    Description = p.Description,
                    Dep = new Department
                    {
                        DepId = p.Dep.DepId,
                        DepName = p.Dep.DepName,
                        Description = p.Dep.Description,
                        CreatedDate = p.Dep.CreatedDate
                        
                    },
                    Users = p.Users.Select(u => new User
                    {
                        UserId = u.UserId,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Email = u.Email,
                        UserName = u.UserName
                 
                    }).ToList()
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Position>> GetPosition(int id)
        {
            var position = await _context.Positions
                .Include(p => p.Dep)
                .FirstOrDefaultAsync(p => p.PosId == id);

            if (position == null)
                return NotFound();

            return position;
        }

        [HttpPost]
        public async Task<ActionResult<Position>> PostPosition(Position position)
        {
            position.Dep = null;

            _context.Positions.Add(position);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPosition), new { id = position.PosId }, position);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutPosition(int id, Position position)
        {
            if (id != position.PosId)
                return BadRequest();

            _context.Entry(position).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }

            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Positions.Any(e => e.PosId == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePosition(int id)
        {
            var position = await _context.Positions.FindAsync(id);
            if (position == null)
                return NotFound();

            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}