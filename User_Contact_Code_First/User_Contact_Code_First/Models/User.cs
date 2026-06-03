using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace User_Contact_Code_First.Models
{
    internal class User
    {
        [Key]
        public int User_Id { get; set; }
        public string F_Name { get; set; }
        public string L_Name { get; set; }
        public bool isAdmin { get; set; }

        public bool isActive { get; set; } = true;

        public ICollection<Contact>? Contacts { get; set; } 
        
    }
}
