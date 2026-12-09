using EmployeeMangement_WebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMangement_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly EmployeDbContext _context;
        public DepartmentController(EmployeDbContext context)
        {
            _context = context;
        }

        [HttpGet("getAllDepartments")]
        public async Task<IActionResult> getAllDepartments()
        {
            var deparments = await _context.Department.ToListAsync();

            if (deparments == null)
            {
                return NotFound("No department found");
            }
            return Ok(deparments);
        }

        [HttpPost("addDepartment")]
        public async Task<IActionResult> addDepartment(Department department)
        {
            var existingdepartments = await _context.Department.FindAsync(department);

            if (existingdepartments != null)
            {
                return Conflict($"Department '{department.departmentName}' already exists.");
            }

            _context.Department.Add(department);
            _context.SaveChanges();
            return Ok(department);
        }


        [HttpPut("updateDepartment")]
        public async Task<ActionResult<string>> updateDepartment(int id, Department department)
        {
            var existingDepartment = _context.Department.Find(id);
            if (existingDepartment == null)
            {
                return NotFound();
            }

            _context.Entry(existingDepartment).CurrentValues.SetValues(department);
            await _context.SaveChangesAsync();
            //return CreateMsg(department);
            return StatusCode(200, $"created the department {department}");


        }

     

        [HttpDelete("deleteDepartment")]
         public  async Task<ActionResult<string>> deleteDepartment(int id)
        {
            var existingDepartment = _context.Department.Find(id);
            if (existingDepartment == null)
            {
                return NotFound();
            }
            _context.Department.Remove(existingDepartment);
            await _context.SaveChangesAsync();
            return StatusCode(200,$"Department successfully deleted {existingDepartment}");
        }



    }
}

