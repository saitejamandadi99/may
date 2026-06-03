using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Movie_Genre_Web_Api.Model
{
    public class UserMovie
    {
        [Key]
        public int UserId { get; set; }
        [Required(ErrorMessage ="Enter the full Name")]
        public string UserFullName { get; set; }
        [Required(ErrorMessage = "Enter the user Name")]

        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter the Password")]
        [DataType(DataType.Password)]

        public string Password { get; set; }
        [RegularExpression("^[0-9]{3}-[0-9]{3}$", ErrorMessage ="The Phone Number must be in the format xxx-xxx")]
        public string UserPhone { get; set; }
        [Required(ErrorMessage ="User Email is Required")]
        [EmailAddress(ErrorMessage ="Email not in proper format")]
        public string UserEmail { get; set; }
        [ForeignKey("UserRole")]
        public int RoleId { get; set; }

        public virtual UserRole? UserRole { get; set; }
    }
}
