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

    }
}
