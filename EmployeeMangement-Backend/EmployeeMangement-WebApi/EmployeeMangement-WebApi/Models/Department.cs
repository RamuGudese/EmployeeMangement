using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeMangement_WebApi.Models
{
    [Table("departments", Schema = "dbo")]
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int departmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Department name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s\-\.]*$", ErrorMessage = "Department name can only contain letters, spaces, hyphens, and dots")]
        public string departmentName { get; set; } = string.Empty;

        
        public bool isActive { get; set; } = true;

      
        public DateTime createdDate { get; set; } = DateTime.Now;

    
        public DateTime modifiedDate { get; set; } = DateTime.Now;
    }
}
