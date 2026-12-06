using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace EmployeeMangement_WebApi.Models
{
    public class EmployeDbContext:DbContext 
    {
        public EmployeDbContext(DbContextOptions<EmployeDbContext> options) : base(options)
        {
        }

        public DbSet<Designation> Designation { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Employee> Employee { get; set; }
    }
}
