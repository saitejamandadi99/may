using Contact_User_Web_Api.Model;
namespace Contact_User_Web_Api.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetUsers();

        Task<User> AddUser(User user);
        Task<User> UpdateUser(int id, User user);
        Task<User> GetById(int id);

        Task<bool> DeleteUser(int id);

    }
}
