using Movie_Genre_Web_Api.Models;

namespace Movie_Genre_Web_Api.Repository
{
    public interface IGenreRepository
    {
        Task<IEnumerable<Genre>> GetGenres();
        //Add method should return the newly added object  Genre  you will get the Id 
        Task<Genre> AddGenre(Genre genre);
        Task<Genre>? GetGenreById(int id);
        Task<Genre>? UpdateGenre(int id, Genre genre);
        Task<bool> DeleteGenre(int id);
    }
}
