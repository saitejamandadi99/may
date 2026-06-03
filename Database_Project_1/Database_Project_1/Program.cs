using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.ComponentModel.Design;
using System.Data;
using System.Threading.Tasks.Dataflow;
using System.Transactions;
namespace Database_Project_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                SqlMethod13();
            }
            catch(Exception e)
            {
                Console.WriteLine("Error Message"+e.Message);
            }
        }
        static void SqlMethod1()
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand("select e.emp_id, e.emp_name, e.salary, d.dept_id, d.dept_name from Employee e inner join department d  on e.dept_id = d.dept_id", conn);
            conn.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            while (sdr.Read())
            {
                Console.WriteLine($"{sdr["Emp_id"]}, {sdr["Emp_name"]}, {sdr["Salary"]}, {sdr["Dept_id"]}, {sdr["Dept_name"]}");
            }
            sdr.Close();
            conn.Close();
        }

        static void SqlMethod2()
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection conn = new SqlConnection(conString))
            {
                SqlCommand cmd = new SqlCommand("select sum(salary) as totalSalary from employee", conn);
                conn.Open();
                object result = cmd.ExecuteScalar();
                Console.WriteLine("Total Salary of the Employees: "+result);
            }

        }

        static void SqlMethod3()
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection conn = new SqlConnection(conString))
            {
                SqlCommand cmd = new SqlCommand("update employee set salary = @price where emp_id = @id",conn);
                conn.Open();
                cmd.Parameters.AddWithValue("@price", 50000);
                cmd.Parameters.AddWithValue("@id", 3);

                int rowsEffected = cmd.ExecuteNonQuery();
                Console.WriteLine($"No of Rows Effected : {rowsEffected}");

                SqlCommand cmd2 = new SqlCommand("select * from Employee where emp_id = @id", conn);
                cmd2.Parameters.AddWithValue("@id", 3);
                SqlDataReader sdr = cmd2.ExecuteReader();
                while (sdr.Read())
                {
                    Console.WriteLine($"Id: {sdr["Emp_id"]}, Name: {sdr["Emp_name"]}, Salary: {sdr["Salary"]}, Dept_ID: {sdr["Dept_id"]}");
                }
            }
        }

        static void SqlMethod4() //stored procedure
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection conn = new SqlConnection(conString))
            {
                SqlCommand cmd2 = new SqlCommand("sp_EmpDetails", conn);
                cmd2.CommandType = CommandType.StoredProcedure; 
                cmd2.Parameters.AddWithValue("@dept_id", 3);
                conn.Open();
                SqlDataReader sdr = cmd2.ExecuteReader();
                while (sdr.Read())
                {
                    Console.WriteLine($"Id: {sdr["Emp_id"]}, Name: {sdr["Emp_name"]}, Dept_Name: {sdr["Dept_Name"]}");
                }
            }
        }

        static void SqlMethod5() //stored procedure out params
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(conString))
            {
                SqlCommand cmd = new SqlCommand("sp_getEmpDetails", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Input parameter
                cmd.Parameters.AddWithValue("@emp_id", 5);

                // Output parameter for Name
                SqlParameter nameParam = new SqlParameter("@emp_name", SqlDbType.VarChar, 200)
                {
                    Direction = ParameterDirection.Output
                };

                // Output parameter for Salary
                SqlParameter salaryParam = new SqlParameter("@salary", SqlDbType.Decimal)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(nameParam);
                cmd.Parameters.Add(salaryParam);

                conn.Open();
                cmd.ExecuteNonQuery();



                string empName = nameParam.Value.ToString();
                decimal salary = Convert.ToDecimal(salaryParam.Value);

                Console.WriteLine($"Name: {empName}, Salary: {salary}");
            }
        }


        static void SqlMethod6() //disconnected architecture
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(conString);
            
                SqlDataAdapter da = new SqlDataAdapter("select * from employee", conn);
                DataTable dt = new DataTable(); //craetion of new table
                da.Fill(dt); // open, fill, retrive, store , close connection
                foreach(DataRow row in dt.Rows)
                {
                    Console.WriteLine($"{row["emp_id"]}, {row["emp_name"]}, {row["salary"]}");
                }
            
        }

        static void SqlMethod7() //using dataset
        {

            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(conString);

            SqlDataAdapter da = new SqlDataAdapter("select * from employee", conn);

            DataSet ds = new DataSet(); // here we are using a dataset
            da.Fill(ds, "Employee"); // open, fill, retrive, store , close connection
            foreach (DataRow row in ds.Tables["Employee"].Rows) //used to access the table. 
            {
                Console.WriteLine($"{row["emp_id"]}, {row["emp_name"]}, {row["salary"]}");
            }

        }

        static void SqlMethod8() // create a table in the memory
        {
            DataTable table = new DataTable("Student");

            DataColumn id = new DataColumn("Id"); //adding the columns and their properties 
            id.DataType = typeof(int);
            id.Unique = true;
            id.AllowDBNull = false;
            id.Caption = "Student_id";
            table.Columns.Add(id);

            DataColumn name = new DataColumn("Name");
            name.MaxLength = 50;
            name.AllowDBNull = false;
            table.Columns.Add(name);

            DataColumn email = new DataColumn("Email");
            email.MaxLength = 100;
            email.Unique = true;
            email.AllowDBNull = false;
            table.Columns.Add(email);
            
            table.PrimaryKey = new DataColumn[] { id }; //adding constraints

            DataRow row1 = table.NewRow();  //adding rows in the table
            row1["Id"]= 1;
            row1["Name"] = "Saiteja";
            row1["Email"] = "Saiteja@gmail.com";
            table.Rows.Add(row1);
           
            table.Rows.Add(2, "ajay", "ajay@gmail.com");   //adding without datarow object

            foreach (DataRow row in table.Rows)  //printing the rows 
            {
                Console.WriteLine($"{row["Id"]} , {row["Name"]}, {row["Email"]}");
            }
        }


        static void sqlMethod9() //data relation class 
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(conString);
            SqlDataAdapter da = new SqlDataAdapter("Select * from employee", conn);
            SqlDataAdapter da1 = new SqlDataAdapter("Select * from department", conn);

            DataSet ds = new DataSet();
            da.Fill(ds, "Employee");
            da1.Fill(ds, "Department");

            DataColumn parentColumn = ds.Tables["Department"].Columns["Dept_Id"];
            DataColumn childColumn = ds.Tables["Employee"].Columns["Dept_Id"];

            DataRelation relDeptEmployee;
            relDeptEmployee =  new DataRelation("DepartmentRelation", parentColumn, childColumn);
            ds.Relations.Add(relDeptEmployee);

            ds.Relations["DepartmentRelation"].ChildKeyConstraint.DeleteRule = Rule.None;

            ds.Relations["DepartmentRelation"].ChildKeyConstraint.UpdateRule = Rule.None;


            foreach (DataRow department in ds.Tables["Department"].Rows)
            {
                Console.WriteLine($"\nFor department : {department["Dept_name"]}\n");

                foreach (DataRow employeeRow in department.GetChildRows("DepartmentRelation"))
                {
                    Console.WriteLine($"{employeeRow["emp_id"]}, {employeeRow["Emp_name"]}, {employeeRow["salary"]}");
                }
            }
        }

        static void SqlMethod10() //sql builder to update / insert / delete
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(conString))
            {
                SqlDataAdapter da_Emp = new SqlDataAdapter("Select * from Employee", conn);
                DataSet ds = new DataSet();

                SqlCommandBuilder builder = new SqlCommandBuilder(da_Emp);

                da_Emp.Fill(ds, "Employee");

                DataTable dt = ds.Tables["Employee"];

                //loading schema 
                da_Emp.FillSchema(dt, SchemaType.Source);
                Console.WriteLine("Existing data");
                foreach(DataRow row in dt.Rows)
                {
                    Console.WriteLine($"{row["emp_name"]}");
                }


                // insertin the data 
                DataRow dr = dt.NewRow();
                dr["Emp_id"] = 38;
                dr["Emp_name"] = "devgan";
                dr["Salary"] = 200000;
                dr["Dept_id"] = 1;

                Console.WriteLine("\nAdding new Employee\n");

                dt.Rows.Add(dr);

                // Update
                Console.WriteLine("\nUpdating employee with ID = 1\n");

                foreach (DataRow row in dt.Rows)
                {
                    if ((int)row["Emp_id"] == 1)
                    {
                        row["Salary"] = 999999; // update salary
                    }
                }

                // Delete
                Console.WriteLine("\nDeleting employee with ID = 2\n");

                foreach (DataRow row in dt.Rows)
                {
                    if ((int)row["Emp_id"] == 2)
                    {
                        row.Delete(); // mark row for deletion
                        break;
                    }
                }
                da_Emp.Update(dt); //updates in the database

                Console.WriteLine("\n Insert completed \n");
            }
        }

        static void SqlMethod11() //using LINQ set functions
        {

            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(conString);

            SqlDataAdapter da = new SqlDataAdapter("select * from employee", conn);
            SqlDataAdapter da2 = new SqlDataAdapter("Select * from Department", conn);

            DataSet ds = new DataSet(); // here we are using a dataset
            da.Fill(ds, "Employee"); // open, fill, retrive, store , close connection
            da2.Fill(ds, "Department");

            //Distinct 

            var DistinctEmployees = ds.Tables["Employee"].AsEnumerable().Select(emp => emp["emp_name"].ToString()).Distinct().OrderBy(empname => empname);
            Console.WriteLine("\nDistinct\n");
            foreach(var emp in DistinctEmployees)
            {
                Console.WriteLine(emp);
            }

            var UnionEmployeeDeparment = ds.Tables["Employee"].AsEnumerable().Select(emp => emp["dept_id"].ToString()).
                                            Union(ds.Tables["Department"].AsEnumerable().Select(dept => dept["Dept_id"].ToString())).OrderByDescending(id => id);
            Console.WriteLine("\nUnion\n");
            foreach(var dept in UnionEmployeeDeparment)
            {
                Console.WriteLine(dept);
            }

            var IntersectEmployeeDeparment = ds.Tables["Employee"].AsEnumerable().Select(emp => emp["dept_id"].ToString()).
                                            Intersect(ds.Tables["Department"].AsEnumerable().Select(dept => dept["Dept_id"].ToString())).OrderDescending();
            Console.WriteLine("\nIntersect\n");
            foreach (var dept in IntersectEmployeeDeparment)
            {
                Console.WriteLine(dept);
            }

            var ExceptEmployeeDeparment = ds.Tables["Department"].AsEnumerable().Select(dept => dept["Dept_id"].ToString())
                                        .Except(ds.Tables["Employee"].AsEnumerable().Select(emp => emp["dept_id"].ToString())).Order();
                                            
            Console.WriteLine("\nExcept\n");
            foreach (var dept in ExceptEmployeeDeparment)
            {
                Console.WriteLine(dept);
            }

            Console.WriteLine("\nAggregate\n");
            //Aggregate functions

            var employee = ds.Tables["Employee"].AsEnumerable().Select(emp => emp);
            var countResultEmployees = employee.Where(emp => (decimal)emp["Salary"] > 35000).Count();
            Console.WriteLine("Count : "+countResultEmployees);

            var avgResultEmployees = employee.Average(emp => (decimal)emp["Salary"]);
            Console.WriteLine("Average: "+ avgResultEmployees);

            var minResultEmployee = employee.MinBy(emp => (decimal)emp["salary"]);
            var maxresultEmployee = employee.MaxBy(emp => (decimal)emp["salary"]);

            Console.WriteLine($"Min:{minResultEmployee["emp_name"]} - {minResultEmployee["salary"]}, Max:{maxresultEmployee["emp_name"]} - {maxresultEmployee["salary"]}");
        }

        static void SqlMethod12() //using LINQ Partition functions
        {

            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(conString);

            SqlDataAdapter da = new SqlDataAdapter("select * from employee", conn);
            SqlDataAdapter da2 = new SqlDataAdapter("Select * from Department", conn);

            DataSet ds = new DataSet(); // here we are using a dataset
            da.Fill(ds, "Employee"); // open, fill, retrive, store , close connection
            da2.Fill(ds, "Department");

            var employee = ds.Tables["Employee"].AsEnumerable().Select(emp => emp);
            var department = ds.Tables["Department"].AsEnumerable().Select(dept => dept);

            var takeMethod = employee.Take(5);
            Console.WriteLine("\nTake\n");

            foreach (var emp in takeMethod)
            {
                Console.WriteLine(emp["emp_Name"]);
            }
            Console.WriteLine("\nTake Last\n");

            var takeLastMethod = employee.TakeLast(5);
            foreach (var emp in takeLastMethod)
            {
                Console.WriteLine(emp["emp_Name"]);
            }
            Console.WriteLine("\nTake While\n");

            var takeWhileMethod = employee.TakeWhile(emp => (int)emp["emp_id"] < 8);
            foreach (var emp in takeWhileMethod)
            {
                Console.WriteLine($"Id : {emp["emp_id"]}, {emp["emp_Name"]}");
            }
            Console.WriteLine("\nSkip\n");
            var skipMethod = employee.Skip(25);
            foreach (var emp in skipMethod)
            {
                Console.WriteLine(emp["emp_Name"]);
            }

            Console.WriteLine("\nSkip While\n");
            var skipWhileMethod = employee.SkipWhile(emp => (int)emp["emp_id"] < 30);
            foreach (var emp in skipMethod)
            {
                Console.WriteLine($"Id : {emp["emp_id"]}, {emp["emp_Name"]}");
            }
        }

        static void SqlMethod13() // disconnected architecture , joins , ds 
        {
            string conString = "Data Source=.;Initial Catalog=joins;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(conString);

            SqlDataAdapter da = new SqlDataAdapter("Select * from employee", conn);
            SqlDataAdapter da2 = new SqlDataAdapter("Select * from department", conn);

            DataSet ds = new DataSet();

            da.Fill(ds, "Employee");
            da2.Fill(ds, "Department");

            var employee = ds.Tables["Employee"].AsEnumerable().Select(emp => emp);
            var department = ds.Tables["Department"].AsEnumerable().Select(dept => dept);

            var joinsQueryResult = from emp in employee
                                   join dept in department on emp["dept_id"] equals dept["dept_id"]
                                   select new { empName = emp["emp_name"], empSalary = emp["salary"], deptId = emp["dept_id"], empId = emp["emp_id"] };
            var joinsMethodResult = employee.Join(department, emp => emp["dept_id"], dept => dept["dept_id"], (emp, dept) => new
            {
                empName = emp["emp_name"],
                deptName = dept["dept_name"],
            });

            Console.WriteLine("\nMethod Syntax Result\n");
            foreach(var emp in joinsMethodResult)
            {
                Console.WriteLine($"{emp.empName} - {emp.deptName}");
            }
            Console.WriteLine("\nQuery Syntax Result\n");
            foreach(var emp in joinsQueryResult)
            {
                Console.WriteLine($"{emp.empName} - {emp.empSalary} - {emp.empId} - {emp.deptId} ");
            }

        }
    }
}
