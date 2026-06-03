namespace Linq_Example_Employee_Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employeeList = new List<Employee>()
            {
                new Employee(1, "Jack", 99999, ["p1", "p2"], "hyderabad"),
                new Employee(2, "Ajay", 32999,["p2", "p3"], "Banglore"),
                new Employee(1, "Vikcy", 29999,["p3", "p4"], "hyderabad"),
                new Employee(1, "Ajith", 9999, ["p4", "p5"], "Banglore"),
            };

            Console.WriteLine("\nDisplay Employees\n");
            var DisplayEmps = from employee in employeeList select employee;

            foreach (var emp in DisplayEmps)
            {
                Console.WriteLine($"{emp.Name} - {emp.Id} - {emp.Salary}");
            }

            Console.WriteLine("\nUsing Method Syntax\n");
            var resultMethod = employeeList.Where(emp => emp.Salary > 35000);
            foreach (var emp in resultMethod)
            {
                Console.WriteLine($"{emp.Name} - {emp.Id} - {emp.Salary}");
            }

            Console.WriteLine("\nUsing Query Syntax\n");
            var resultQuery = from emp in employeeList where emp.Salary > 35000 select emp;
            foreach (var emp in resultQuery)
            {
                Console.WriteLine($"{emp.Name} - {emp.Id} - {emp.Salary}");
            }


            var resultHra = from emp in employeeList
                            where emp.Salary > 35000
                            select new
                            {
                                empname = emp.Name,
                                empsalary = emp.Salary,
                                hra = emp.Salary * 0.1
                            };

            Console.WriteLine("\nResult - Hra\n");
            foreach (var emp in resultHra)
            {
                Console.WriteLine($"{emp.empname} - {emp.empsalary} - {emp.hra}");
            }

            Console.WriteLine("\nSelect Many Example\n");

            var resultProjectSelectMany = employeeList.SelectMany(emp => emp.ProjectList).Distinct();
            foreach (var project in resultProjectSelectMany)
            {
                Console.WriteLine(project);
            }

            Console.WriteLine("\nSelect Many using Query SYntax\n");

            var resultProjectQuery = (from emp in employeeList
                                     from project in emp.ProjectList
                                     select project).Distinct();
            foreach (var project in resultProjectQuery)
            {
                Console.WriteLine(project);
            }

            Console.WriteLine("\nGroup by\n");
            var resultGroupBy = employeeList.GroupBy(e => e.Location).OrderBy(emp=>emp.Key);
            foreach(var emp in resultGroupBy)
            {
                Console.WriteLine(emp.Key);
                foreach(var e in emp)
                {
                    Console.WriteLine(e.Name);
                }
                Console.WriteLine();

            }

            //order by query 
            var resultGroupByQuery = from emp in employeeList group emp by emp.Location into grp orderby grp.Key select grp;
            foreach(var e in resultGroupByQuery)
            {
                Console.WriteLine(e.Key);
            }
        }
    }
}
