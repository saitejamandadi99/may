using Movie_Genre_Web_Api.Models;
using Movie_Genre_Web_Api.Repository;

namespace Movie_Genre_Web_Api.Services
{
    public class MovieService : IMovieService
    {

        private readonly IMovieRepository _movieRepo;
        public MovieService(IMovieRepository movieRepo)
        {
            _movieRepo = movieRepo;
        }
        public async Task<Movie> AddMovie(Movie movie)
        {
            var newMovie = await _movieRepo.AddMovie(movie);
            return newMovie;
        }

        public async Task<bool> DeleteMovie(int id)
        {
            var result = await _movieRepo.DeleteMovie(id);
            return result; 
        }

        public async Task<IEnumerable<Movie>> GetByGenreCode(string genrecode)
        {
            var movies = await _movieRepo.GetByGenreCode(genrecode);
            return movies;
        }

        public async Task<IEnumerable<Movie>> GetByGenreId(int genreid)
        {

            var movies = await _movieRepo.GetByGenreId(genreid);
            return movies;
        }

        public async Task<Movie>? GetMovieById(int id)
        {
            var movie = await _movieRepo.GetById(id);
            return movie;
        }

        public async Task<IEnumerable<Movie>> GetMovies()
        {
            var movies = await _movieRepo.GetMovies();
            return movies;
        }

        public async Task<Movie> UpdateMovie(int id, Movie movie)
        {
            var updateMovie = await _movieRepo.UpdateMovie(id, movie);
            return updateMovie;
        }
    }
}
