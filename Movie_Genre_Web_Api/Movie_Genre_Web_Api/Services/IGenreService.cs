using Movie_Genre_Web_Api.Models;
namespace Movie_Genre_Web_Api.Services
{
    public interface IGenreService
    {
        Task<IEnumerable<Genre>> GetGenres();
        Task<Genre> AddGenre(Genre genre);
        Task<Genre>? UpdateGenre(int id, Genre genre);
        Task<Genre>? GetGenreById(int id);
        Task<bool> DeleteGenre(int id);
    }
}
