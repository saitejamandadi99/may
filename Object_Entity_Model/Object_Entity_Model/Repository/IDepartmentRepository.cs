using Object_Entity_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_Entity_Model.Repository
{
    internal interface IDepartmentRepository
    {
       void AddDepartment();
       void ViewDepartment();
       void UpdateDepartment();
       void DeleteDepartment();

        Department GetById();
    }
}
