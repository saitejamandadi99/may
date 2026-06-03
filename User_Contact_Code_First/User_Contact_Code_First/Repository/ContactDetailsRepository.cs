using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Contact_Code_First.Data;
using User_Contact_Code_First.Models;

namespace User_Contact_Code_First.Repository
{
    internal class ContactDetailsRepository : IContactDetailsRepository
    {
        public UserContext uc { get; set; }
        public ContactDetailsRepository()
        {
            uc = new UserContext();
        }
        public void AddContactDetails()
        {
            Console.WriteLine("\n---Adding Contact Detail---\n");

            Console.WriteLine("Enter the Contact Id of Contact Details");
            int.TryParse(Console.ReadLine(), out int contactId);

            var contact = uc.Contacts.Find(contactId);
            if (contact == null)
            {
                Console.WriteLine("contact does not exists");
                return;
            }
            if (!contact.isActive) //checking if contact is active to update
            {
                Console.WriteLine("Cannot create contacts details to contact who are not active");
                return;
            }
            Console.WriteLine("Enter the type of Contact PhoneNumber / email");
            string type = Console.ReadLine();
            Console.WriteLine("Enter the value of Contact");
            string value = Console.ReadLine();
           

            var contactDetails = new Contact_Details { Type =type , TypeValue= value, Contact_Id = contactId };
            uc.Contact_Details.Add(contactDetails);
            uc.SaveChanges();
        }
        public void ViewContactDetails()
        {
            Console.WriteLine("\n---Viewing Contact Details ---\n");
            var contact_details = uc.Contact_Details.ToList();
            foreach (var contact in contact_details)
            {
                Console.WriteLine($"ID : {contact.Contact_Details_Id} , Type: {contact.Type}, Value: {contact.TypeValue}, ContactId : {contact.Contact_Id} ");
                Console.WriteLine("----------------");
            }
            Console.WriteLine();
        }

        public void ViewContact_ContactDetails()
        {
            Console.WriteLine("\n---Viewing Contact Contact Details ---\n");
            var contact_details = uc.Contact_Details.Include(detail=>detail.Contact).ToList();
            foreach (var contact in contact_details)
            {
                Console.WriteLine($"ID : {contact.Contact_Details_Id} , Type: {contact.Type}, Value: {contact.TypeValue}, ContactId : {contact.Contact_Id} , ContactName : {contact.Contact.F_Name}");
                Console.WriteLine("----------------");
            }
            Console.WriteLine();
        }
        public Contact_Details GetById()
        {
            Console.WriteLine("Enter the Id to find the Contact Details");
            int.TryParse(Console.ReadLine(), out int contactDetailsId);
            var contact_Detail = uc.Contact_Details.Find(contactDetailsId);
            return contact_Detail;
        }

        public void UpdateContactDetails()
        {

            Console.WriteLine("\n---Updating  Contact Detail---\n");
            var contact_Detail = GetById();
            if (contact_Detail != null)
            {
                Console.WriteLine("enter contact id ");
                int.TryParse(Console.ReadLine(), out int contactId);
                var contact = uc.Contacts.Find(contactId);
                if (contact == null)
                {
                    Console.WriteLine("contact does not exists");
                    return;
                }
                if (!contact.isActive) //checking if contact is active to update
                {
                    Console.WriteLine("Cannot create contact details to contact who are not active");
                    return;
                }
                var user = uc.Users.Find(contact.User_Id);
                if(user == null)
                {
                    Console.WriteLine("User not found for contact id");
                    return;
                }
                if (!user.isActive)
                {
                    Console.WriteLine("User is not Active to update the contact details");
                    return;
                }
                contact_Detail.Contact_Id = contactId;
                Console.WriteLine("Enter Type to update");
                contact_Detail.Type = Console.ReadLine();
                Console.WriteLine("Enter value to update");
                contact_Detail.TypeValue = Console.ReadLine();
                uc.Contact_Details.Update(contact_Detail);
                uc.SaveChanges();
                return;
            }
            Console.WriteLine("Did not found any Contact Details with this Id");
        }
        public void DeleteContactDetails()
        {

            Console.WriteLine("\n---Deleting Contact Detail---\n");
            //sets the isActive to false;
            var contact_detail = GetById();
            if (contact_detail != null)
            {
                uc.Contact_Details.Remove(contact_detail);
                uc.SaveChanges();
                return;
            }
            Console.WriteLine("Did not found any Contact Details with this Id");

        }
    }
}
