using Microsoft.EntityFrameworkCore;
using Movie_Genre_Web_Api.Data;
using Movie_Genre_Web_Api.Models;
using Movie_Genre_Web_Api.Repository;
using System.Runtime.CompilerServices;

namespace Movie_Genre_Web_Api.Repository
{
    public class GenreRepository : IGenreRepository
    {
        private readonly DatabaseContext _context;
        public GenreRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetGenres()
        {
            return await _context.Genres.Include(m=>m.Movies).ToListAsync(); // Use asynchronous operation to connect to DB
        }
        // Assume that the data is coming from somewhere -Front End
        public async Task<Genre> AddGenre(Genre genre)
        {
            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();
            return genre;
        }
        public async Task<Genre>? GetGenreById(int id)
        {
            Genre? genre = await _context.Genres.FindAsync(id);
            return genre;
        }

        public async Task<Genre>? UpdateGenre(int id, Genre genre)
        {
            Genre? existingGenre = _context.Genres.Find(id);
            if (existingGenre != null)
            {
                _context.Entry(existingGenre).CurrentValues.SetValues(genre);
                await _context.SaveChangesAsync();
            }
            return genre;
        }
        public async Task<bool> DeleteGenre(int id)
        {
            //Should we check if the genre has been deleted?
            Genre? genre = await GetGenreById(id);
            if (genre != null)
            {
                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

    }
}
