using Microsoft.EntityFrameworkCore;
using Movie_Genre_Web_Api.Data;
using Movie_Genre_Web_Api.DTO;

namespace Movie_Genre_Web_Api.Repository
{
    public class AuthRepository:IAuthRepository
    {
        private readonly DatabaseContext _context;
        public AuthRepository(DatabaseContext context)
        {
            _context = context;
        }

        public LoginResponseDTO Login(LoginRequestDTO login)
        {
            var user = _context.UserMovie.Include(u => u.UserRole).FirstOrDefault(u => u.UserName == login.UserName && u.Password == login.Password);
            LoginResponseDTO response; //creating the instance of the login response.
            if (user != null)
            {
                response = new LoginResponseDTO { IsSuccess = true, UserMovie = user, Token = "" };
                return response;
            }
            response = new LoginResponseDTO { IsSuccess = false, UserMovie = null, Token = "" };
            return response;
        }

    }
}
