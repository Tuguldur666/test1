using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test1.Models;

namespace test1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly DadlagContext _context;

        public DepartmentsController(DadlagContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetDepartments()
        {
            var departments = await _context.Departments
                .Select(d => new
                {
                    d.DepId,
                    d.DepName,
                    description = d.Description, 
                    d.CreatedDate,
                    positionCount = d.Positions.Count,
                    userCount = d.Users.Count
                })
                .ToListAsync();

            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetDepartment(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Positions)
                .Include(d => d.Users)
                .FirstOrDefaultAsync(d => d.DepId == id);

            if (department == null)
                return NotFound();

            return new
            {
                department.DepId,
                department.DepName,
                description = department.Description,  
                department.CreatedDate,
                positionCount = department.Positions.Count,
                userCount = department.Users.Count,
                positions = department.Positions.Select(p => new
                {
                    p.PosId,
                    p.PositionName,
                    p.Description
                }),
                users = department.Users.Select(u => new
                {
                    u.UserId,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.UserName,
                    u.IsActive
                })
            };
        }


        [HttpPost]
        public async Task<ActionResult<Department>> PostDepartment(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDepartment), new { id = department.DepId }, department);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> PutDepartment(int id, Department department)
        {
            if (id != department.DepId)
                return BadRequest();

            var existingDepartment = await _context.Departments.FindAsync(id);
            if (existingDepartment == null)
                return NotFound();

       
            existingDepartment.DepName = department.DepName;
            existingDepartment.Description = department.Description;
           

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return NotFound();

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}