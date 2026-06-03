using Movie_Genre_MVC_code_First.Models;
namespace Movie_Genre_MVC_code_First.Repository
{
    public interface IMovieRepository
    {
        IEnumerable<Movie> DisplayMovie();
        void AddMovie(Movie movie);
        void UpdateMovie(Movie movie);
        void DeleteMovie(int movieId);
        Movie GetMovieById(int movieId);

    }
}
