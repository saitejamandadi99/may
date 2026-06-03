using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Contact_User_Web_Api.Model
{
    public class Contact_Details
    {
        [Key]
        public int Contact_Details_Id { get; set; }

        public string Type { get; set; }
        public string TypeValue { get; set; }
        [ForeignKey("Contact")]
        public int ContactId { get; set; }

        public Contact? Contact { get; set; }
    }
}
