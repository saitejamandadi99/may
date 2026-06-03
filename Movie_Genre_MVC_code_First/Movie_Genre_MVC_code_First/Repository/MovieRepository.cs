using Microsoft.EntityFrameworkCore;
using Movie_Genre_MVC_code_First.Data;
using Movie_Genre_MVC_code_First.Models;

namespace Movie_Genre_MVC_code_First.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly DatabaseContext _context;
        public MovieRepository(DatabaseContext context)
        {
            _context = context;
        }

        public void AddMovie(Movie movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
        }

        public void DeleteMovie(int movieId)
        {
            var movie = GetMovieById(movieId);
            _context.Movies.Remove(movie);
            _context.SaveChanges();

        }

        public IEnumerable<Movie> DisplayMovie()
        {
            var movies = _context.Movies.Include(m=>m.Genre).ToList();
            return movies;
        }

        public Movie GetMovieById(int movieId)  
        {
            var movie = _context.Movies.Find(movieId);
            return movie;
        }

        public void UpdateMovie(Movie movie)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
        }
    }
}
