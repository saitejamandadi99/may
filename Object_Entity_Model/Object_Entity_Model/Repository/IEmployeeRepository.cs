using Object_Entity_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Entity_Model.Repository
{
    internal interface IEmployeeRepository
    {
        void ViewEmployees();
        void AddEmployee();
        void UpdateEmployee();
        void DeleteEmployee();

        Employee GetById();
    }
}
