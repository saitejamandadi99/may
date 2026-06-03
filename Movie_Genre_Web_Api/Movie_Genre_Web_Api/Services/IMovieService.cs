using Movie_Genre_Web_Api.Models;

namespace Movie_Genre_Web_Api.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetMovies();
        Task<Movie> AddMovie(Movie movie);
        Task<Movie>? GetMovieById(int id);
        Task<Movie> UpdateMovie(int id, Movie movie);
        Task<bool> DeleteMovie(int id);

        Task<IEnumerable<Movie>> GetByGenreId(int genreid);
        Task<IEnumerable<Movie>> GetByGenreCode(string genrecode);

    }
}
