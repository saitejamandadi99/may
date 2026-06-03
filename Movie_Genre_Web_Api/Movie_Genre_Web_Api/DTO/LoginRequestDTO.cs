using System.ComponentModel.DataAnnotations;

namespace Movie_Genre_Web_Api.DTO
{
    public class LoginRequestDTO
    {
        [Required(ErrorMessage ="Enter the Username")]
        public string UserName { get; set; }
        [Required(ErrorMessage ="Enter the password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
