using Movie_Genre_Web_Api.Models;
namespace Movie_Genre_Web_Api.Repository
{
    public interface IMovieRepository
    {

        Task<IEnumerable<Movie>> GetMovies();
        Task<Movie> AddMovie(Movie movie);
        Task<Movie>? UpdateMovie(int id, Movie movie);
        Task<Movie>? GetById(int movieId);
        Task<bool> DeleteMovie(int movieId);

        Task<IEnumerable<Movie>> GetByGenreId(int genreId);
        Task<IEnumerable<Movie>> GetByGenreCode(string genreCode);

    }
}
