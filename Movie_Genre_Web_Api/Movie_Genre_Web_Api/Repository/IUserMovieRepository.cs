using Movie_Genre_Web_Api.Model;

namespace Movie_Genre_Web_Api.Repository
{
    public interface IUserMovieRepository
    {
        Task<IEnumerable<UserMovie>> GetUsers();
        Task<UserMovie> AddUser(UserMovie user);
        Task<bool> DeleteUser(int id);
        Task<UserMovie?> UpdateUser(int id, UserMovie user);

        Task<UserMovie?> GetUserById(int id);

    }
}
