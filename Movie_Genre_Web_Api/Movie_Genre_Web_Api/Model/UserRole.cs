using System.ComponentModel.DataAnnotations;

namespace Movie_Genre_Web_Api.Model
{
    public enum Role { ADMIN, MEMBER}
    public class UserRole
    {

        [Key]
        public int RoleId { get; set; }
        [Required(ErrorMessage ="Role is required")]
        public Role Role { get; set; }
        public virtual IEnumerable<UserMovie>? UserMovie { get; set; }

    }
}
