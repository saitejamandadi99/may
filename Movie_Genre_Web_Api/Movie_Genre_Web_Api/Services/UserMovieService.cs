using Microsoft.AspNetCore.Mvc.ModelBinding;
using Movie_Genre_Web_Api.Model;
using Movie_Genre_Web_Api.Repository;

namespace Movie_Genre_Web_Api.Services
{
    public class UserMovieService : IUserMovieService
    {

        private readonly IUserMovieRepository _repo;
        public UserMovieService(IUserMovieRepository repo)
        {
            _repo = repo;
        }
        public async Task<UserMovie> AddUser(UserMovie user)
        {
            var result = await _repo.AddUser(user);
            return result;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var result = await _repo.DeleteUser(id);
            return result;
        }

        public async Task<IEnumerable<UserMovie>> GetUsers()
        {
            var result = await _repo.GetUsers();
            return result;
        }

        public async Task<UserMovie?> UpdateUser(int id, UserMovie user)
        {
            var result = await _repo.UpdateUser(id, user);
            return result;
        }

        public async Task<UserMovie?> GetUserById(int id)
        {
            var result = await _repo.GetUserById(id);
            return result;
        }
    }
}
