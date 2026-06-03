using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq_Example_Employee_Class
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
        public string Location { get; set; }

        public List<string> ProjectList { get; set; }
        public Employee(int id, string name, int salary, List<string> projects, string location)
        {
            Id = id;
            Name = name;
            Salary = salary;
            ProjectList = projects;
            Location = location;
        }


    }
}
