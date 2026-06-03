using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Middleware_mvc_Custom_middleware.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Middleware_mvc_Custom_middleware.Controllers
{
    public class HomeController : Controller
    {


        private readonly ILogger<HomeController> _logger;

        //declaring an object for totalusers in HomeController.
        //pass the parameter of the same class in HomController constructor. 
        //.net core will create this object as singleton(added in the program.cs file) 
        //pass it to the constructor
        private readonly TotalUsers _tu;

        private readonly VisitCounterService _vcs;
        public HomeController(ILogger<HomeController> logger, TotalUsers tu, VisitCounterService vcs) //dependency injection
        {
            _logger = logger;
            _tu = tu;
            _vcs = vcs;
        }

        public IActionResult Index()
        {
            ViewData["Desc"] = "This is my index page";
            ViewBag.Contents = "This is the index page and also the first landing page of the application";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ShowTotalUsers()
        {
            //TotalUsers tu = new TotalUsers();

            //invoke the method to get the values 
            long totalUsers = _tu.GetTotalUsers();

            //pass a data of type long to the view. 
            return View(totalUsers);
        }

        public IActionResult ShowCount()
        {
            int count = _vcs.IncrementAndGetCount();
            return View(count);
        }

        public IActionResult ReadFormData() //in home index 
        {
            string name = Request.Form["name"];
            string gender = Request.Form["gender"];
            string data = $"Name : {name} , Gender: {gender}";
            return View("ReadFormData", data);
        }

        //action to get data from query string , take paramters as primitive type
        public IActionResult GetQueryParameters(string name, string gender)
        {
            ViewBag.QueryStrName = name;
            ViewBag.QueryStrGender = gender;
            return View("Index"); //return the View Index
        }

        //Action to see TempData value lives/stays even after redirection 
        public IActionResult TempDataExample()
        {
            TempData["currentDay"] = DateTime.Now;
            TempData["currentYear"] = DateTime.Today.Year;
            ViewBag.currentMonth = DateTime.Today.Month;
            return RedirectToAction("TempDataDisplay");
        }

        public IActionResult TempDataDisplay()
        {
            return View();
        }


        public IActionResult ViewDemo()
        {
            return View();
        }

        //session storage 

        public IActionResult SetSessionVariables()
        {
            HttpContext.Session.SetString("username", "saiteja");
            HttpContext.Session.SetInt32("userId", 100);
            return View();
        }

        public IActionResult GetSessionVariables()
        {
            return View();
        }

        //Redirecting the Action to Another URL

        public IActionResult RedirectToUrl()
        {
            return Redirect("/home/ViewDemo");
        }

        //Redirect to another route specify the new route using controller and action  

        public IActionResult RedirectToNewRoute()
        {
            return RedirectToRoute(new { Controller = "Person", action = "RegisterPerson" });
        }


        //RETURING THE JSON AND CONTENT FROM THE ACTION METHOD 
        public IActionResult GetStringFromMethod()
        {
            return Content("Returning string from the controller action method");
        }

        public IActionResult GetJsonFromAction()
        {
            Student s = new Student() { Name = "Saiteja", Maths = 90, English = 90, Science = 90 };

            return Json(s);
        }

        //USING COOKIES TO GET AND SET THE DATA 

        public IActionResult SetCookies()
        {
            Response.Cookies.Append("username", "saitejaMandadi");
            return Content("Added a cookie"); 
        }

        public IActionResult GetCookies()
        {
            var result = Request.Cookies["username"];
            return Content($"The value of the username : {result}");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
   