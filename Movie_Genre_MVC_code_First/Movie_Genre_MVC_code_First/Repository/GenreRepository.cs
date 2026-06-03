using Movie_Genre_MVC_code_First.Data;
using Movie_Genre_MVC_code_First.Models;

namespace Movie_Genre_MVC_code_First.Repository
{
    public class GenreRepository : IGenreRepository
    {
        private readonly DatabaseContext _context;

        //.net core automatically creates the dependency injection for the context 
        public GenreRepository(DatabaseContext context)
        {
            _context = context;
        }
        public void AddGenre(Genre genre)
        {
            _context.Genres.Add(genre);
            _context.SaveChanges();
        }

        public void DeleteGenre(int genreId)
        {
            var genre = GetGenreById(genreId);
            
            _context.Genres.Remove(genre);
            _context.SaveChanges();
        }

        public IEnumerable<Genre> DisplayGenre()
        {
            var genres = _context.Genres.ToList();
            return genres;
        }

        public Genre GetGenreById(int genreId)
        {
            var genre = _context.Genres.Find(genreId);
            return genre;
        }

        public void UpdateGenre(Genre genre)
        {
            _context.Genres.Update(genre);
            _context.SaveChanges(); 
        }
    }
}
