using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Movie_Genre_Web_Api.Data;
using Movie_Genre_Web_Api.Models;

namespace Movie_Genre_Web_Api.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly DatabaseContext _context;

        public MovieRepository(DatabaseContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Movie>> GetMovies()
        {
            var movies =await _context.Movies.Include(g=>g.Genre).ToListAsync();
            return movies;
        }

        public async Task<Movie> AddMovie(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }
        public async Task<Movie> GetById(int movieId)
        {
            var movie =await _context.Movies.FindAsync(movieId);
            return movie;
        }
        public async Task<bool> DeleteMovie(int movieId)
        {
            var existingMovie = await GetById(movieId);
            if(existingMovie == null)
            {
                return false;
            }
            _context.Remove(existingMovie);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Movie>? UpdateMovie(int id, Movie movie)
        {
            var existingMovie = await GetById(id);
            if (existingMovie != null)
            {
                _context.Entry(existingMovie).CurrentValues.SetValues(movie);
                await _context.SaveChangesAsync();
                return movie;
            }
            return existingMovie;
        }

        public async Task<IEnumerable<Movie>> GetByGenreId(int genreId)
        {
            var moviesGetByGenreId = await _context.Movies.Include(g=>g.Genre).Where(m=>m.Genre.GenreId == genreId).ToListAsync();
            return moviesGetByGenreId;

        }

        public async Task<IEnumerable<Movie>> GetByGenreCode(string genreCode)
        {
            var moviesGetByGenreCode = await _context.Movies.Include(g => g.Genre).Where(m => m.Genre.GenreCode == genreCode).ToListAsync();
            return moviesGetByGenreCode;
        }
    }
}
