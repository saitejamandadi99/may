using Object_Entity_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Entity_Model.Repository
{
    internal class EmployeeRepository:IEmployeeRepository
    {

        public JoinsContext context { get; set; }
        public EmployeeRepository()
        {
            context = new JoinsContext();
        }
        public void AddEmployee()
        {
                Console.WriteLine("Enter the EmloyeeId to add a employee");
                int.TryParse(Console.ReadLine(), out int empId);

                Console.WriteLine("Enter the Employee Name");
                string empName = Console.ReadLine();

                Console.WriteLine($"Enter the Salary of the Employee : {empId}");
                decimal.TryParse(Console.ReadLine(), out decimal salary);

                Console.WriteLine("Enter the department Id");
                int.TryParse(Console.ReadLine(), out int deptId);

                Employee emp = new Employee { EmpId = empId, EmpName = empName, Salary = salary, DeptId = deptId };

                context.Employees.Add(emp);
                context.SaveChanges();
                Console.WriteLine("Employee Added");   
        }

        public void ViewEmployees()
        {
                var employees = context.Employees.ToList();
                foreach (var emp in employees)
                {
                    Console.WriteLine($"{emp.EmpId}-{emp.EmpName}-{emp.Salary}_{emp.DeptId}");
                }
                Console.WriteLine();
        }

        public Employee GetById()
        {
            Console.WriteLine("Enter the Id :");
            int.TryParse(Console.ReadLine(), out int empId);
            var emp = context.Employees.Find(empId);
            return emp;
        }
        public void DeleteEmployee()
        {
                Console.WriteLine("\n----Delete Employee----\n");
                var emp = GetById();
                if (emp != null)
                {
                    context.Employees.Remove(emp);
                    context.SaveChanges();
                    return;
                }
                Console.WriteLine($"could not find the employee with id");
        }

        public void UpdateEmployee()
        {
                Console.WriteLine("\n------Update Employee------\n");
                var emp = GetById();
                if (emp != null)
                {
                    Console.WriteLine("Enter the name to udpate: ");
                    string empName = Console.ReadLine();

                    Console.WriteLine("Enter the salary to update: ");
                    decimal.TryParse(Console.ReadLine(), out decimal salary);

                    emp.EmpName = empName;
                    emp.Salary = salary;

                    context.Employees.Update(emp);
                    context.SaveChanges();
                    return;
                }
                Console.WriteLine($"could not find the employee with id");
        }
    }
}
