using Movie_Genre_MVC_code_First.Models;

namespace Movie_Genre_MVC_code_First.Repository
{
    public interface IGenreRepository
    {
        IEnumerable<Genre> DisplayGenre();
        void AddGenre(Genre genre);
        void UpdateGenre(Genre genre);
        void DeleteGenre(int genreId);

        Genre GetGenreById(int genreId);
    }
}
