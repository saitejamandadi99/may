using System.ComponentModel.DataAnnotations;

namespace Contact_User_Web_Api.Model
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string First_Name { get; set; }
        public string Last_Name { get; set; }

        public bool isAdmin { get; set; }
        public bool isActive { get; set; } = true;
        public ICollection<Contact>? Contact { get; set; } 

    }
}
