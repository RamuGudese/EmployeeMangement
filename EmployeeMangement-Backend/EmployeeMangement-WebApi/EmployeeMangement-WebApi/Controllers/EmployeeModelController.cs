using EmployeeMangement_WebApi.Filters;
using EmployeeMangement_WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMangement_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeModelController : ControllerBase
    {
        private readonly EmployeDbContext _context;

        public EmployeeModelController(EmployeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] int? designationId = null,
            [FromQuery] string? city = null,
            [FromQuery] string? state = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page <= 0)
                    return BadRequest("Page must be a positive number.");

                if (pageSize <= 0 || pageSize > 100)
                    return BadRequest("Page size must be between 1 and 100.");

                if (designationId.HasValue && designationId.Value <= 0)
                    return BadRequest("Designation ID must be a positive number.");

                IQueryable<Employee> query = _context.Employee.AsNoTracking();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string searchTerm = search.Trim();
                    query = query.Where(e =>
                        (e.name != null && e.name.Contains(searchTerm)) ||
                        (e.email != null && e.email.Contains(searchTerm)) ||
                        (e.contactNo != null && e.contactNo.Contains(searchTerm)));
                }

                if (designationId.HasValue)
                    query = query.Where(e => e.designationId == designationId.Value);

                if (!string.IsNullOrWhiteSpace(city))
                    query = query.Where(e => e.city != null && e.city == city.Trim());

                if (!string.IsNullOrWhiteSpace(state))
                    query = query.Where(e => e.state != null && e.state == state.Trim());

                int totalCount = await query.CountAsync();
                var employees = await query
                    .OrderBy(e => e.employeeId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                return Ok(new
                {
                    employees,
                    page,
                    pageSize,
                    totalCount,
                    totalPages
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unable to retrieve employees. {ex.Message}");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid employee ID.");

                var employee = await _context.Employee
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.employeeId == id);

                return employee == null
                    ? NotFound("Employee not found.")
                    : Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unable to retrieve employee. {ex.Message}");
            }
        }

        [HttpPost]
        [EmployeeValidationFilter]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {
            try
            {
                if (!await _context.Designation.AnyAsync(d => d.designationId == employee.designationId))
                    return BadRequest("Designation ID does not exist.");

                bool emailExists = await _context.Employee
                    .AnyAsync(e => e.email == employee.email);

                if (emailExists)
                    return Conflict("An employee with this email already exists.");

                employee.employeeId = 0;
                employee.createdDate = DateTime.Now;
                employee.modifiedDate = DateTime.Now;

                _context.Employee.Add(employee);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = employee.employeeId }, employee);
            }
            catch (DbUpdateException ex)
            {
                return Conflict($"Unable to create employee. {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unable to create employee. {ex.Message}");
            }
        }

        [HttpPut("{id:int}")]
        [EmployeeValidationFilter]
        public async Task<IActionResult> Update(int id, [FromBody] Employee employee)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid employee ID.");

                if (id != employee.employeeId)
                    return BadRequest("Employee ID in the URL and body do not match.");

                var existingEmployee = await _context.Employee.FindAsync(id);
                if (existingEmployee == null)
                    return NotFound("Employee not found.");

                if (!await _context.Designation.AnyAsync(d => d.designationId == employee.designationId))
                    return BadRequest("Designation ID does not exist.");

                bool emailExists = await _context.Employee
                    .AnyAsync(e => e.email == employee.email && e.employeeId != id);

                if (emailExists)
                    return Conflict("An employee with this email already exists.");

                DateTime? createdDate = existingEmployee.createdDate;
                _context.Entry(existingEmployee).CurrentValues.SetValues(employee);
                existingEmployee.createdDate = createdDate;
                existingEmployee.modifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return Conflict($"Unable to update employee. {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unable to update employee. {ex.Message}");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid employee ID.");

                var employee = await _context.Employee.FindAsync(id);
                if (employee == null)
                    return NotFound("Employee not found.");

                _context.Employee.Remove(employee);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return Conflict($"Unable to delete employee. {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unable to delete employee. {ex.Message}");
            }
        }
    }
}
