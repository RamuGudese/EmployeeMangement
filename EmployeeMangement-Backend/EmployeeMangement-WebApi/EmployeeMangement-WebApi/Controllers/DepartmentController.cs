using EmployeeMangement_WebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
        public IActionResult getAllDepartments()
        {
            var deparments = _context.Department.ToList();
            return Ok(deparments);
        }

        [HttpPost("addDepartment")]
        public IActionResult addDepartment(Department department)
        {
            _context.Department.Add(department);
            _context.SaveChanges();
            return Ok(department);
        }

        [HttpPut("updateDepartment")]
        public IActionResult updateDepartment(int id, Department department)
        {
            var existingDepartment = _context.Department.Find(id);
            if (existingDepartment == null)
            {
                return NotFound();
            }

            _context.Entry(existingDepartment).CurrentValues.SetValues(department);
            _context.SaveChanges();
            return Ok(department);
        }
        [HttpDelete("deleteDepartment")]
         public IActionResult deleteDepartment(int id)
        {
            var existingDepartment = _context.Department.Find(id);
            if (existingDepartment == null)
            {
                return NotFound();
            }
            _context.Department.Remove(existingDepartment);
            _context.SaveChanges();
            return Ok();
        }



    }
}

