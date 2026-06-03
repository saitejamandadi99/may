using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Contact_User_Web_Api.Model
{
    public class Contact
    {
        [Key]
        public int ContactId { get; set; }
        public string First_Name { get; set; }
        public string Last_Name { get; set; }

        public bool isActive { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }

        public User? User { get; set; }

        public ICollection<Contact_Details>? Contact_Details { get; set; }

    }
}
