using Microsoft.EntityFrameworkCore;
using Employee_Department_MVC_CodeFirst.Models;
namespace Employee_Department_MVC_CodeFirst.Data
{
    public class EmployeeContext : DbContext
    {
        public EmployeeContext()
        {
            
        }

        public EmployeeContext(DbContextOptions<EmployeeContext> options) : base(options)
        {

        }

        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }

    }
}
