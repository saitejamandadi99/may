using Contact_User_Web_Api.Model;
using Contact_User_Web_Api.Repository;
using System.Runtime.CompilerServices;

namespace Contact_User_Web_Api.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<User> AddUser(User user)
        {
            var newUser = await _repo.AddUser(user);
            return newUser;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var result = await _repo.DeleteUser(id);
            return result;
        }

        public async Task<User> GetById(int id)
        {
            var user = await _repo.GetById(id);
            return user;
        }

        public async Task<IEnumerable<User>> GetUsers()
        {
            var users =await _repo.GetUsers();
            return users;
        }

        public async Task<User> UpdateUser(int id, User user)
        {
            var updatedUser = await _repo.UpdateUser(id, user);
            return updatedUser;
        }
    }
}
