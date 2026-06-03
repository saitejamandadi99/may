using Object_Entity_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Entity_Model.Repository
{
    internal class DepartmentRepository : IDepartmentRepository
    {
        public JoinsContext context { get; set; }
        public DepartmentRepository()
        {
            context = new JoinsContext();
        }

        public void AddDepartment()
        {
                Console.Write("Enter the DeptId: ");
                int.TryParse(Console.ReadLine(), out int deptId);

                Console.Write("Enter the Department name : ");
                string deptName = Console.ReadLine();

                Console.Write("Enter the Department Code : ");
                string deptCode = Console.ReadLine();

                Department dept = new Department { DeptId = deptId, DeptCode = deptCode, DeptName = deptName };


                context.Departments.Add(dept);
                context.SaveChanges();
                Console.WriteLine("Added Department");
        }

        public void ViewDepartment()
        {
                var departments = context.Departments.ToList();
                foreach (var dept in departments)
                {
                    Console.WriteLine($"{dept.DeptId} - {dept.DeptName} - {dept.DeptCode}");
                }
                Console.WriteLine();   
        }

        public Department GetById()
        {
            Console.WriteLine("Enter the ID of the department");
            int.TryParse(Console.ReadLine(), out int deptId);
            var department = context.Departments.Find(deptId);
            return department;
        }

        public void UpdateDepartment()
        {
                Console.WriteLine("\n----Update Department------\n");
                var dept = GetById();
                if (dept != null)
                {
                    Console.WriteLine("Enter the dept Code to udpate");
                    dept.DeptCode = Console.ReadLine();

                    Console.WriteLine("Enter the dept Name to update");
                    dept.DeptName = Console.ReadLine();

                    context.Departments.Update(dept);
                    context.SaveChanges();
                    return;
                }
                Console.WriteLine($"Not found to udpate");   
        }

        public void DeleteDepartment()
        {
                Console.WriteLine("\n----Delete Deparment-----\n");

                var dept = GetById();
                if (dept != null)
                {
                    context.Departments.Remove(dept);
                    context.SaveChanges();
                    return;
                }
                Console.WriteLine($"dept Id not found to delete");
        }
    }
}
