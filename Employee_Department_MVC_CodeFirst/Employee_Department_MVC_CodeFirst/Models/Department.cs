using System.ComponentModel.DataAnnotations;

namespace Employee_Department_MVC_CodeFirst.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }

        [Required(ErrorMessage = "Department Name is Required")]
        [MinLength(2, ErrorMessage = "Minimum 2 characters required")]
        [MaxLength(30, ErrorMessage = "Maximum 30 characters allowed")]
        public string DeptName { get; set; }

        [Required(ErrorMessage = "Department Code is Required")]
        [MinLength(2, ErrorMessage = "Minimum 2 characters required")]
        [MaxLength(10, ErrorMessage = "Maximum 10 characters allowed")]
        public string DeptCode { get; set; }

        public virtual ICollection<Employee>? Employees { get; set; }
    }
}