using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EmployeeMangement_WebApi.Models
{
    [Table("employee", Schema = "dbo")]
    public class Employee
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int employeeId { get; set; }

        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Employee name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]*$", ErrorMessage = "Employee name can only contain letters and spaces")]
        public string? name { get; set; }

        [Required(ErrorMessage = "Contact number is required")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Contact number must be between 10 and 15 digits")]
        [RegularExpression(@"^[0-9]{10,15}$", ErrorMessage = "Contact number must contain only digits (10-15 digits)")]
        public string? contactNo { get; set; }

        [Required(ErrorMessage = "Email ID is required")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? email { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]*$", ErrorMessage = "City name can only contain letters and spaces")]
        public string? city { get; set; }

        [Required(ErrorMessage = "State is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "State name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]*$", ErrorMessage = "State name can only contain letters and spaces")]
        public string? state { get; set; }

        [Required(ErrorMessage = "Pin code is required")]
        [StringLength(10, MinimumLength = 5, ErrorMessage = "Pin code must be between 5 and 10 characters")]
        [RegularExpression(@"^[0-9]{5,10}$", ErrorMessage = "Pin code must contain only digits (5-10 digits)")]
        public string? pinCode { get; set; }

        public string? altContactNo { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? address { get; set; }

        [Required(ErrorMessage = "Designation ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Designation ID must be a positive number")]
        public int designationId { get; set; }


        public DateTime? createdDate { get; set; } = DateTime.Now;


        public DateTime? modifiedDate { get; set; } = DateTime.Now;

        public string Role { get; set; } = string.Empty;

        [JsonIgnore]
        public string? Password { get; set; }
    }

    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;

    }
}
