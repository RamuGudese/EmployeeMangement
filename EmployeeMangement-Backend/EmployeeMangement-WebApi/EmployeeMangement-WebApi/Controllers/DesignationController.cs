
using EmployeeMangement_WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMangement_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly EmployeDbContext _context;

        public DesignationController(EmployeDbContext context)
        {
            _context = context;
        }

        // GET: api/designation
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search = null,
            [FromQuery] int? departmentId = null,
            [FromQuery] string sortBy = "designationName",
            [FromQuery] string sortDirection = "asc",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (departmentId.HasValue && departmentId.Value <= 0)
                return BadRequest("Department ID must be a positive number.");

            if (page <= 0)
                return BadRequest("Page must be a positive number.");

            if (pageSize <= 0 || pageSize > 100)
                return BadRequest("Page size must be between 1 and 100.");

            IQueryable<Designation> query =
                _context.Designation.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string searchTerm = search.Trim();
                query = query.Where(d => d.designationName.Contains(searchTerm));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(d => d.departmentId == departmentId.Value);
            }

            bool descending = sortDirection.Equals(
                "desc",
                StringComparison.OrdinalIgnoreCase);

            if (!descending && !sortDirection.Equals(
                    "asc",
                    StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Sort direction must be 'asc' or 'desc'.");
            }

            switch (sortBy.Trim().ToLowerInvariant())
            {
                case "id":
                    query = descending
                        ? query.OrderByDescending(d => d.designationId)
                        : query.OrderBy(d => d.designationId);
                    break;

                case "departmentid":
                case "department":
                    query = descending
                        ? query.OrderByDescending(d => d.departmentId).ThenByDescending(d => d.designationId)
                        : query.OrderBy(d => d.departmentId).ThenBy(d => d.designationId);
                    break;

                case "name":
                case "designationname":
                    query = descending
                        ? query.OrderByDescending(d => d.designationName).ThenByDescending(d => d.designationId)
                        : query.OrderBy(d => d.designationName).ThenBy(d => d.designationId);
                    break;

                default:
                    return BadRequest("Sort by must be 'id', 'name', or 'departmentId'.");
            }

            int totalCount = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var designations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            PagedDesignationResponse response = new(
                designations,
                page,
                pageSize,
                totalCount,
                totalPages);

            return Ok(response);
        }

        // GET: api/designation/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid designation ID.");

            var designation =
                await _context.Designation.FindAsync(id);

            if (designation == null)
                return NotFound("Designation not found.");

            return Ok(designation);
        }

        // POST: api/designation
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Designation designation)
        {
            // Normalize input
            designation.designationName =
                designation.designationName.Trim();

            // Check duplicate designation
            bool exists = await _context.Designation.AnyAsync(
                d => d.designationName == designation.designationName
            );

            if (exists)
                return Conflict("Designation already exists.");

            _context.Designation.Add(designation);

            int v = await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = designation.designationId },
                designation
            );
        }

        // PUT: api/designation/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] Designation designation)
        {
            if (id <= 0)
                return BadRequest("Invalid designation ID.");

            // Check URL ID and body ID
            if (id != designation.designationId)
                return BadRequest("ID mismatch.");

            var existingDesignation =
                await _context.Designation.FindAsync(id);

            if (existingDesignation == null)
                return NotFound("Designation not found.");

            designation.designationName =
                designation.designationName.Trim();

            // Check duplicate name excluding current record
            bool exists = await _context.Designation.AnyAsync(
                d => d.designationName == designation.designationName       
                     && d.designationId != id
            );

            if (exists)
                return Conflict("Designation already exists.");

            existingDesignation.designationName =
                designation.designationName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/designation/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid designation ID.");

            var designation =
                await _context.Designation.FindAsync(id);

            if (designation == null)
                return NotFound("Designation not found.");

            _context.Designation.Remove(designation);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
