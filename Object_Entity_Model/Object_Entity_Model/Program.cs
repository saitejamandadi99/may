using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Object_Entity_Model.Models;
using Object_Entity_Model.Repository;
using System.ComponentModel.DataAnnotations;

namespace Object_Entity_Model
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //DepartmentRepository deptRepo = new DepartmentRepository();
                //deptRepo.ViewDepartment();
                //deptRepo.AddDepartment();
                //deptRepo.ViewDepartment();
                //deptRepo.UpdateDepartment();
                //deptRepo.ViewDepartment();
                //deptRepo.DeleteDepartment();
                //deptRepo.ViewDepartment();

                EmployeeRepository empRepo = new EmployeeRepository();
                empRepo.ViewEmployees();
                empRepo.AddEmployee();
                empRepo.ViewEmployees();
                empRepo.UpdateEmployee();
                empRepo.ViewEmployees();
                empRepo.DeleteEmployee();
                empRepo.ViewEmployees();
                

            }
            catch(Exception e)
            {
                Console.WriteLine("Error Occured: "+e);
            }
        }   
    }
}
