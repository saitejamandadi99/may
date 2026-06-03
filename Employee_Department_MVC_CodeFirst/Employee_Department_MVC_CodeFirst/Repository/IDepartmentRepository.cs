using Employee_Department_MVC_CodeFirst.Models;

namespace Employee_Department_MVC_CodeFirst.Repository
{
    public interface IDepartmentRepository
    {
        void AddDepartment(Department dept);
        IEnumerable<Department> DisplayDepartments();
        void UpdateDepartment(Department dept);

        void DeleteDepartment(int deptId);
        Department GetDepartmentById(int deptId);
    }
}
