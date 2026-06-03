using Movie_Genre_Web_Api.Models;
using Movie_Genre_Web_Api.Repository;

namespace Movie_Genre_Web_Api.Services
{
    public class GenreService : IGenreService
    {

        private readonly IGenreRepository _genreRepo;
        private readonly IMovieRepository _movieRepo;


        public GenreService(IGenreRepository genreRepo, IMovieRepository movieRepo)
        {
            _movieRepo = movieRepo;
            _genreRepo = genreRepo;
        }

        public async Task<IEnumerable<Genre>> GetGenres()
        {
            var genres = await _genreRepo.GetGenres();
            return genres;
        }

        public async Task<Genre> AddGenre(Genre genre)
        {
            var newGenre = await _genreRepo.AddGenre(genre);
            return newGenre;
        }

        public async Task<bool> DeleteGenre(int id)
        {
            var movies = await _movieRepo.GetByGenreId(id);
            if(!movies.Any())
            {
                bool result = await _genreRepo.DeleteGenre(id);
                return result;
            }
            return false;
        }

        public async Task<Genre>? GetGenreById(int id)
        {
            var existingGenre = await _genreRepo.GetGenreById(id);
            return existingGenre;
        }

        

        public async Task<Genre>? UpdateGenre(int id, Genre genre)
        {
            var Updategenre = await _genreRepo.UpdateGenre(id, genre);
            return Updategenre;
        }
    }
}
