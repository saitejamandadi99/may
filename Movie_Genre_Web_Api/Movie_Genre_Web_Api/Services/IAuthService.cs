using Movie_Genre_Web_Api.DTO;

namespace Movie_Genre_Web_Api.Services
{
    public interface IAuthService
    {
        LoginResponseDTO Login(LoginRequestDTO login);
    }
}
