using Movie_Genre_MVC_code_First.Models;

using Microsoft.AspNetCore.Mvc;
using Movie_Genre_MVC_code_First.Repository;

namespace Movie_Genre_MVC_code_First.Controllers
{
    public class GenreController : Controller
    {

        private readonly IGenreRepository _repo; //Myobject

        public GenreController(IGenreRepository repo) //this is being created by DI container no of .net core. 
        {
            _repo = repo; //assing the container created object to my object 
        }

        //home page
        public IActionResult Index()
        {
            IEnumerable<Genre> genres = _repo.DisplayGenre();
            return View(genres);
        }

        [HttpGet]
        public IActionResult AddGenre()
        {
            //This view should display the form to add the Genre
            return View(new Genre());
        }

        [HttpPost]

        public IActionResult AddGenre(Genre genre)
        {
            //save the data in the database - call a method of the repository
            if (ModelState.IsValid)
            {
                _repo.AddGenre(genre);
                return RedirectToAction("Index");
            }
            else return View(genre);
        }

        [HttpGet]

        public IActionResult UpdateGenre(int genreId)
        {
           Genre genre =  _repo.GetGenreById(genreId);
            return View(genre);
        }

        [HttpPost]

        public IActionResult UpdateGenre(Genre genre)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateGenre(genre);
                return RedirectToAction("Index");
            }
            else return View(genre);
        }


        [HttpGet]
        public IActionResult DeleteGenre(int genreId)
        {
            var genre = _repo.GetGenreById(genreId);
            return View(genre);
        }

        [HttpPost]

        public IActionResult DeleteGenre(Genre genre)
        {
            _repo.DeleteGenre(genre.GenreId);
            return RedirectToAction("index");
        }
    }
}
