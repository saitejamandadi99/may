using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Movie_Genre_MVC_code_First.Data;
using Movie_Genre_MVC_code_First.Models;
using Movie_Genre_MVC_code_First.Repository;
using Movie_Genre_MVC_code_First.ViewModel;

namespace Movie_Genre_MVC_code_First.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieRepository _repo;
        private readonly IGenreRepository _genreRepo;

        public MovieController(IMovieRepository movieRepo, IGenreRepository genreRepo)
        {
            _repo = movieRepo;
            _genreRepo = genreRepo;
        }
        public IActionResult Index()
        {
            var movies = _repo.DisplayMovie();
            return View(movies);
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            //get a list of genres
            var genres = _genreRepo.DisplayGenre();
            var listGenres = genres.Select(genre => new SelectListItem { Value = genre.GenreId.ToString(), Text = genre.GenreDesc });
            ViewBag.Genres = listGenres;
            return View();
        }

        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _repo.AddMovie(movie);
                return RedirectToAction("Index");
            }
            else
            {
                var genres = _genreRepo.DisplayGenre();
                var listGenres = genres.Select(genre => new SelectListItem { Value = genre.GenreId.ToString(), Text = genre.GenreDesc });
                return View(movie); //displaying the error states
            }
        }

        [HttpGet]
        public IActionResult DeleteMovie(int movieId)
        {
            var movie = _repo.GetMovieById(movieId);
            var genres = _genreRepo.DisplayGenre();
            var listGenres = genres.Select(genre => new SelectListItem { Value = genre.GenreId.ToString(), Text = genre.GenreDesc });
            ViewBag.Genres = listGenres;
            return View(movie);
        }

        [HttpPost]
        public IActionResult DeleteMovie(Movie movie)
        {
            _repo.DeleteMovie(movie.MovieId);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult UpdateMovie(int movieId)
        {
            var movie = _repo.GetMovieById(movieId);
            var genres = _genreRepo.DisplayGenre();
            var listGenres = genres.Select(genre => new SelectListItem { Value = genre.GenreId.ToString(), Text = genre.GenreDesc });
            ViewBag.Genres = listGenres;
            return View(movie);
        }

        [HttpPost]
        public IActionResult UpdateMovie(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateMovie(movie);
                return RedirectToAction("Index");
            }
                return View(movie);
        }



        public IActionResult MovieViewModelDetail()
        {
            var movies = _repo.DisplayMovie();
            var moviesVM = new List<ModelViewModel>();

            foreach(var m in movies)
            {
                ModelViewModel mv = new ModelViewModel();
                mv.MovieId = m.MovieId;
                mv.Title = m.MovieTitle;
                mv.MovieStatus = m.Status;
                mv.Rating = m.Rating;
                if(m.Rating == 1 || m.Rating == 2)
                {
                    mv.Color = "red";
                }
                else if(m.Rating == 3 || m.Rating == 4)
                {
                    mv.Color = "blue";
                }
                else
                {
                    mv.Color = "green";
                }
                mv.ReleaseDate = m.ReleaseDate;
                mv.NoOfDays = DateTime.Today - m.ReleaseDate;

                mv.GenreCode = m.Genre.GenreCode;
                mv.GenreDesc = m.Genre.GenreDesc;
                moviesVM.Add(mv);
            }
            return View(moviesVM);
        }

    }
}
