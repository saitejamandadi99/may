using Movie_Genre_Web_Api.DTO;
namespace Movie_Genre_Web_Api.Repository
{
    public interface IAuthRepository
    {
        LoginResponseDTO Login(LoginRequestDTO login);

    }
}
