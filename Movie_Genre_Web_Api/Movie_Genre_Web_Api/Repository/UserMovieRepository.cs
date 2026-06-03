using Microsoft.EntityFrameworkCore;
using Movie_Genre_Web_Api.Data;
using Movie_Genre_Web_Api.Model;

namespace Movie_Genre_Web_Api.Repository
{
    public class UserMovieRepository : IUserMovieRepository
    {
        private readonly DatabaseContext _context;
        public UserMovieRepository(DatabaseContext context)
        {
            _context = context;
        }
        public async Task<UserMovie> AddUser(UserMovie user)
        {
            _context.UserMovie.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user =await _context.UserMovie.FindAsync(id);
            if(user == null)
            {
                return false;
            }
            _context.UserMovie.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserMovie>> GetUsers()
        {
            var users = await _context.UserMovie.ToListAsync();
            return users;
        }

        public async Task<UserMovie?> UpdateUser(int id, UserMovie user)
        {
            var existingUser = await _context.UserMovie.FindAsync(id);
            if(existingUser == null)
            {
                return null;
            }
            _context.Entry(existingUser).CurrentValues.SetValues(user);
            await _context.SaveChangesAsync();
            return user;
        }

       public async Task<UserMovie?> GetUserById(int id)
        {
            var user = await _context.UserMovie.FindAsync(id);
            return user;
        }
    }
}
