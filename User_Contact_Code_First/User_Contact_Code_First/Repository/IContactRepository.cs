using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Contact_Code_First.Models;

namespace User_Contact_Code_First.Repository
{
    internal interface IContactRepository
    {
        void AddContact();
        void ViewContact();

        Contact GetById();
        void UpdateContact();
        void DeleteContact();
    }
}
