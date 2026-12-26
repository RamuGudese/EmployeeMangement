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

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO credentials, CancellationToken cancellationToken)
        {
            string email = credentials.Email.Trim();
            var employee = await _context.Employee
                .AsNoTracking()
                .Where(e => e.email == email)
                .Select(e => new
                {
                    e.employeeId,
                    e.name,
                    e.email,
                    e.Role,
                    e.Password
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (employee is null || !string.Equals(employee.Password, credentials.Password, StringComparison.Ordinal))
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(new
            {
                employee.employeeId,
                employee.name,
                employee.email,
                employee.Role
            });
        }

        [HttpPost] // HTTP post  , this method will create a new  record in the database and it will be called when the client sends a POST request to the API endpoint 
        [EmployeeValidationFilter]  // this is a validation class which will validate the employee object before it is passed to the create method and if the validation fails it will return a bad request response to the client
        public async Task<IActionResult> Create([FromBody] Employee employee) //from the body we are getting the Employee Object and and refering or passing argument employees to store the object instance

        //creating create class by retunrning the IactionResult which  must retunr the HTTP response code and the data to the clinent and  it is async method which will be executed in the background and relase the thread and task will complete the task will garenty us will complete in the future 
        {
            try  // enableing the exceptions to be handled in the catch block
            {
                if (!await _context.Designation.AnyAsync(d => d.designationId == employee.designationId))  // this line will check the any employee is  there in our db or not ,anyAsync will check atleast one matching record exist or not if not will retunr the excetipns  message
                    return BadRequest("Designation ID does not exist."); // this is the exception message which will be retunred to the client if the designation id does not exist in our db

                bool emailExists = await _context.Employee
                    .AnyAsync(e => e.email == employee.email); // checkes whether the exail exist or not , and .AnyAsyc will check the email exist or not if exist iwilll return ture and else false

                if (emailExists)
                    return Conflict("An employee with this email already exists."); // if exmaiExists is tre this line tell to the client  , Email have Already exist in our db and we cant add

                employee.employeeId = 0;  // this line will set the employeeId to 0 when creating a new employee, so that the database will generate a new unique ID for the employee
                employee.createdDate = DateTime.Now;  // this line will set the created date to the current date and time when the employee is created
                employee.modifiedDate = DateTime.Now; //  this line will set the modified date to the current date and time when the employee is created

                _context.Employee.Add(employee); // this line tell the DbContext which acts like bringe betweeen the application and database, it tell we  new exployee is added to the database and it will be tracked by the DbContext
                await _context.SaveChangesAsync(); // this line will the change and it will await (relased the thread) until the DbContext saves the changes to the database, and it will return the number of records affected by the operation

                return CreatedAtAction(nameof(GetById), new { id = employee.employeeId }, employee); // this line will return the HTTP response code 201 Created, and it will also include the location of the newly created employee resource in the response headers, and it will also include the employee object in the response body
            } // closeing  the try block and opening the catch block to handle the exceptions
            catch (DbUpdateException ex) //  handling  DbUpdate exception in the catch block and it will return the conflict status code 409 and it will also include the exception message in the response body
            {
                return Conflict($"Unable to create employee. {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex) // handleing  the Excetions if any other exceipton  and retunr the status code500 and showing the Unalbe to create the exmployee and the excetipn message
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
