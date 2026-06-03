using Microsoft.AspNetCore.Mvc;
using Middleware_mvc_Custom_middleware.Models;
namespace Middleware_mvc_Custom_middleware.Controllers
{
    public class StudnentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            string sname = student.Name;
            int maths = student.Maths;
            int science = student.Science;
            int english = student.English;
            int total = maths + science + english;
            float average = total / 3f;
            string grade="";
            if(average >= 75)
            {
                grade = "distinction";
            }
            else if (average >= 60)
            {
                grade = "A";
            }
            else if (average >= 50)
            {
                grade = "B";
            }
            else if (average >= 35)
            {
                grade = "Pass";
            }
            else
            {
                grade = "Fail";
            }


            ViewBag.Name = sname;
            ViewBag.Maths = maths;
            ViewBag.Science = science;
            ViewBag.English= english;
            ViewBag.Total = total;
            ViewBag.Average = average;
            ViewBag.Grade = grade;
            return View();
        }
    }
}
