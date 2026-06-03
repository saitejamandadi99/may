using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace User_Contact_Code_First.Models
{
    internal class Contact_Details
    {
        [Key]
        public int Contact_Details_Id { get; set; }
        public string Type { get; set; }
        public string TypeValue { get; set; }

        [ForeignKey("Contact")]
        public int Contact_Id { get; set; }

        //Navigation propery here 
        public Contact Contact { get; set; }
    }
}
