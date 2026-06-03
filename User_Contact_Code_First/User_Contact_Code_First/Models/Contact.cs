using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace User_Contact_Code_First.Models
{
    internal class Contact
    {
        [Key]
        public int Contact_Id { get; set; }
        public string F_Name { get; set; }
        public string L_Name { get; set; }

        public bool isActive { get; set; }
        [ForeignKey("User")]
        public int User_Id { get; set; }

        public User User { get;set; }
        public ICollection<Contact_Details>? Contact_Detail { get; set; }

    }
}
