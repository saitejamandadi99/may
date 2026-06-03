using Movie_Genre_Web_Api.Model;

namespace Movie_Genre_Web_Api.DTO
{
    public class LoginResponseDTO
    {
        public bool IsSuccess { get; set; }
        public UserMovie UserMovie { get; set; }

        public string Token { get; set; }
    }
}
