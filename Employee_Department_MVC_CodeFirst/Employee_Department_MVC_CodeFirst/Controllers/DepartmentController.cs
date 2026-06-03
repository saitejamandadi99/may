using Employee_Department_MVC_CodeFirst.Models;
using Employee_Department_MVC_CodeFirst.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Department_MVC_CodeFirst.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _deptRepo;

        public DepartmentController(IDepartmentRepository deptRepo)
        {
            _deptRepo = deptRepo;
        }

        // Index
        public IActionResult Index()
        {
            var departments = _deptRepo.DisplayDepartments();
            return View(departments);
        }

        // Add GET
        [HttpGet]
        public IActionResult AddDepartment()
        {
            return View(new Department());
        }

        // Add POST
        [HttpPost]
        public IActionResult AddDepartment(Department department)
        {
            if (ModelState.IsValid)
            {
                _deptRepo.AddDepartment(department);
                return RedirectToAction("Index");
            }

            return View(department);
        }

        // Update GET
        [HttpGet]
        public IActionResult UpdateDepartment(int deptId)
        {
            var department = _deptRepo.GetDepartmentById(deptId);
            return View(department);
        }

        // Update POST
        [HttpPost]
        public IActionResult UpdateDepartment(Department department)
        {
            if (ModelState.IsValid)
            {
                _deptRepo.UpdateDepartment(department);
                return RedirectToAction("Index");
            }

            return View(department);
        }

        // Delete GET
        [HttpGet]
        public IActionResult DeleteDepartment(int deptId)
        {
            var department = _deptRepo.GetDepartmentById(deptId);
            return View(department);
        }

        // Delete POST
        [HttpPost]
        public IActionResult DeleteDepartment(Department department)
        {
            _deptRepo.DeleteDepartment(department.DeptId);
            return RedirectToAction("Index");
        }
    }
}