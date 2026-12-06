using EmployeeMangement_WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeMangement_WebApi.Filters
{
    public sealed class EmployeeValidationFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ActionArguments.TryGetValue("employee", out var value) ||
                value is not Employee employee)
            {
                return;
            }

            employee.name = employee.name?.Trim() ?? string.Empty;
            employee.contactNo = employee.contactNo?.Trim() ?? string.Empty;
            employee.email = employee.email?.Trim() ?? string.Empty;
            employee.city = employee.city?.Trim() ?? string.Empty;
            employee.state = employee.state?.Trim() ?? string.Empty;
            employee.pinCode = employee.pinCode?.Trim() ?? string.Empty;
            employee.altContactNo = employee.altContactNo?.Trim();
            employee.address = employee.address?.Trim();

            if (!string.IsNullOrWhiteSpace(employee.altContactNo) &&
                !System.Text.RegularExpressions.Regex.IsMatch(employee.altContactNo, @"^[0-9]{10,15}$"))
            {
                context.ModelState.AddModelError(
                    nameof(employee.altContactNo),
                    "Alternate contact number must contain only digits (10-15 digits)");
            }

            if (!context.ModelState.IsValid)
            {
                context.Result = new BadRequestObjectResult(context.ModelState);
            }
        }
    }
}
