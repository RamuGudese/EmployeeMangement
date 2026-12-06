using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeMangement_WebApi.Models
{
    [Table("designation", Schema = "dbo")]
    public class Designation
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int designationId { get; set; }

        [Required(ErrorMessage = "Department ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Department ID must be a positive number")]
        public int departmentId { get; set; }

        [Required(ErrorMessage = "Designation name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Designation name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-\.]*$", ErrorMessage = "Designation name can only contain letters, spaces, hyphens, and dots")]
        public string designationName { get; set; } = string.Empty;
    }
}
