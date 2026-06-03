using Employee_Department_MVC_CodeFirst.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Employee_Department_MVC_CodeFirst.Models;
using Employee_Department_MVC_CodeFirst.ViewModel;
namespace Employee_Department_MVC_CodeFirst.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _empRepo;
        private readonly IDepartmentRepository _deptRepo;
        public EmployeeController(IEmployeeRepository empRepo, IDepartmentRepository deptRepo)
        {
            _empRepo = empRepo;
            _deptRepo = deptRepo;
        }
        public IActionResult Index()
        {
            var employees = _empRepo.DisplayEmployee();
            return View(employees);
        }
        [HttpGet]
        public IActionResult AddEmployee()
        {
            var departments = _deptRepo.DisplayDepartments();
            var listDepartments = departments.Select(dept => new SelectListItem { Value = dept.DeptId.ToString(), Text=dept.DeptName });
            ViewBag.Departments = listDepartments;
            return View();
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee emp)
        {
            if (ModelState.IsValid)
            {
                _empRepo.AddEmployee(emp);
                return RedirectToAction("Index");
            }
            else
            {
                var departments = _deptRepo.DisplayDepartments();
                var listDepartments = departments.Select(dept => new SelectListItem { Value = dept.DeptId.ToString(), Text = dept.DeptName });
                ViewBag.Departments = listDepartments;
                return View(emp);
            }
        }

        [HttpGet]
        public IActionResult UpdateEmployee(int empId)
        {
            var employee = _empRepo.GetEmployeeById(empId);

            var departments = _deptRepo.DisplayDepartments();

            var listDepartments = departments.Select(dept =>
                new SelectListItem
                {
                    Value = dept.DeptId.ToString(),
                    Text = dept.DeptName
                });

            ViewBag.Departments = listDepartments;

            return View(employee);
        }

        [HttpPost]
        public IActionResult UpdateEmployee(Employee emp)
        {
            if (ModelState.IsValid)
            {
                _empRepo.UpdateEmployee(emp);
                return RedirectToAction("Index");
            }

            var departments = _deptRepo.DisplayDepartments();

            var listDepartments = departments.Select(dept =>
                new SelectListItem
                {
                    Value = dept.DeptId.ToString(),
                    Text = dept.DeptName
                });

            ViewBag.Departments = listDepartments;

            return View(emp);
        }

        [HttpGet]
        public IActionResult DeleteEmployee(int empId)
        {
            var employee = _empRepo.GetEmployeeById(empId);

            var departments = _deptRepo.DisplayDepartments();

            var listDepartments = departments.Select(dept => new SelectListItem {
                    Value = dept.DeptId.ToString(),
                    Text = dept.DeptName
                });

            ViewBag.Departments = listDepartments;

            return View(employee);
        }

        [HttpPost]
        public IActionResult DeleteEmployee(Employee emp)
        {
            _empRepo.DeleteEmployee(emp.EmpId);
            return RedirectToAction("Index");
        }


        public IActionResult ViewEmployeeModel()
        {
            var employees = _empRepo.DisplayEmployee();

            List<ModelViewModel> empVM = new List<ModelViewModel>();

            foreach (var e in employees)
            {
                ModelViewModel vm = new ModelViewModel();

                vm.EmpId = e.EmpId;
                vm.EmployeeName = e.EmpName;
                vm.Email = e.Email;
                vm.PhoneNumber = e.PhoneNumber;
                vm.Salary = e.Salary;

                vm.DepartmentName = e.Department?.DeptName;

                vm.DepartmentCode =e.Department?.DeptCode;


                if (e.Salary <= 20000)
                {
                    vm.Color = "red";
                    vm.SalaryCategory = "Low Salary";
                }
                else if (e.Salary > 20000 &&
                        e.Salary <= 50000)
                {
                    vm.Color = "orange";
                    vm.SalaryCategory = "Medium Salary";
                }
                else
                {
                    vm.Color = "green";
                    vm.SalaryCategory = "High Salary";
                }

                empVM.Add(vm);
            }

            return View(empVM);
        }
    }
}
