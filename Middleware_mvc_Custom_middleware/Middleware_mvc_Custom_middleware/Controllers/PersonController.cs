using Microsoft.AspNetCore.Mvc;
using Middleware_mvc_Custom_middleware.Models;

namespace Middleware_mvc_Custom_middleware.Controllers
{
    public class PersonController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegisterPerson()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegisterPerson(Person person)
        {
            string n = person.Name;
            string g = person.Gender;
            string e = person.Email;
            ViewBag.Name = n;
            ViewBag.Gender = g;
            ViewBag.Email = e;
            return View();
        }
    }
}
