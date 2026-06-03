using Employee_Department_MVC_CodeFirst.Models;

namespace Employee_Department_MVC_CodeFirst.Repository
{
    public interface IEmployeeRepository
    {
        void AddEmployee(Employee emp);
        IEnumerable<Employee> DisplayEmployee();
        void UpdateEmployee(Employee emp);
        void DeleteEmployee(int empId);
        Employee GetEmployeeById(int empId);
    }
}
