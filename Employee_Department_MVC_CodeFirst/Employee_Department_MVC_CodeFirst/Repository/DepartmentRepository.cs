using Employee_Department_MVC_CodeFirst.Data;
using Employee_Department_MVC_CodeFirst.Models;

namespace Employee_Department_MVC_CodeFirst.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly EmployeeContext _context;

        public DepartmentRepository(EmployeeContext context)
        {
            _context = context;
        }
        public void AddDepartment(Department dept)
        {
            _context.Departments.Add(dept);
            _context.SaveChanges();
        }

        public void DeleteDepartment(int deptId)
        {
            var department = GetDepartmentById(deptId);
            _context.Departments.Remove(department);
            _context.SaveChanges();
        }

        public IEnumerable<Department> DisplayDepartments()
        {
            var departments = _context.Departments.ToList();
            return departments;
        }

        public Department GetDepartmentById(int deptId)
        {
            var dept = _context.Departments.Find(deptId);
            return dept;
        }

        public void UpdateDepartment(Department dept)
        {
            _context.Departments.Update(dept);
            _context.SaveChanges();
        }
    }
}
