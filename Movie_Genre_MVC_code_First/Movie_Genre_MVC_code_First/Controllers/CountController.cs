using Microsoft.AspNetCore.Mvc;
using Movie_Genre_MVC_code_First.Repository;

namespace Movie_Genre_MVC_code_First.Controllers
{
    public class CountController : Controller
    {
        private readonly IVisitorCount _repo;
        public CountController(IVisitorCount repo)
        {
            _repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CheckVisitors()
        {
            ViewBag.Count1 = _repo.GetCount();
            ViewBag.Count2 = _repo.GetCount();
            return View();
        }

    }
}
