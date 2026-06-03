using Contact_User_Web_Api.Data;
using Contact_User_Web_Api.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Contact_User_Web_Api.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly DatabaseContext _context;
        public UserRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<User> AddUser(User user)
        {
             _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _context.Users.ToListAsync();  
        }

        public async Task<User> GetUserById(int id)
        {
            var user =await _context.Users.FindAsync(id);
            return user;
        }

        public async Task<User> UpdateUser(int id, User user)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if(existingUser != null)
            {
                _context.Entry(existingUser).CurrentValues.SetValues(user);
                await _context.SaveChangesAsync();
                return existingUser;
            }
                return null;
            
        }

        public async Task<User> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            return user;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user =await GetById(id);
            if(user == null)
            {
                return false;
            }
            user.isActive = false;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
