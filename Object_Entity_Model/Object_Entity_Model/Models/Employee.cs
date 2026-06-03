using System;
using System.Collections.Generic;

namespace Object_Entity_Model.Models;

public partial class Employee
{
    public int EmpId { get; set; }

    public string EmpName { get; set; } = null!;

    public decimal? Salary { get; set; }

    public int? DeptId { get; set; }

    public int? ManagerId { get; set; }

    public string? EmailId { get; set; }

    public string? PhoneNumber { get; set; }

    public virtual Department? Dept { get; set; }

    public virtual ICollection<Employee> InverseManager { get; set; } = new List<Employee>();

    public virtual Employee? Manager { get; set; }
}
