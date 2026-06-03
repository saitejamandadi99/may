using Employee_Department_MVC_CodeFirst.Data;
using Employee_Department_MVC_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Department_MVC_CodeFirst.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {

        private readonly EmployeeContext _context;
        public EmployeeRepository(EmployeeContext context)
        {
            _context = context;
        }
        public void AddEmployee(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
        }

        public void DeleteEmployee(int empId)
        {
            var emp = _context.Employees.Find(empId);
            _context.Employees.Remove(emp);
            _context.SaveChanges();
        }

        public IEnumerable<Employee> DisplayEmployee()
        {
            var employees = _context.Employees.Include(e=>e.Department).ToList();
            return employees;
        }

        public Employee GetEmployeeById(int empId)
        {
            var employee = _context.Employees.Find(empId);
            return employee;
        }

        public void UpdateEmployee(Employee emp)
        {
            _context.Employees.Update(emp);
            _context.SaveChanges();
        }
    }
}
