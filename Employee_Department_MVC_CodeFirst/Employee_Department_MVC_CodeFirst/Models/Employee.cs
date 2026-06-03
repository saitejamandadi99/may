using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_Department_MVC_CodeFirst.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        [Required(ErrorMessage = "Employee Name is Required")]
        [MinLength(3, ErrorMessage = "Minimum 3 characters required")]
        [MaxLength(30, ErrorMessage = "Maximum 30 characters allowed")]
        public string EmpName { get; set; }

        [Required(ErrorMessage = "Salary is Required")]
        [Range(1000, 1000000,
            ErrorMessage = "Salary must be between 1000 and 1000000")]
        public int Salary { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Enter valid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is Required")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Department is Required")]
        [ForeignKey("Department")]
        public int DeptId { get; set; }

        public virtual Department? Department { get; set; }
    }
}