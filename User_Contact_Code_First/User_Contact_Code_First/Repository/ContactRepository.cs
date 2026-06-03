using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using User_Contact_Code_First.Data;
using User_Contact_Code_First.Models;

namespace User_Contact_Code_First.Repository
{
    internal class ContactRepository : IContactRepository
    {

        public UserContext uc { get; set; }
        public ContactRepository()
        {
            uc = new UserContext();
        }
        public void AddContact()
        {
            Console.WriteLine("\n---Adding Contact----\n");
            Console.WriteLine("Enter the User Id of Contact");
            int.TryParse(Console.ReadLine(), out int userId);
            
            var user = uc.Users.Find(userId);
            if (user == null)
            {
                Console.WriteLine("User does not exists");
                return;
            }
            if (!user.isActive) //checking if user is active to update
            {
                Console.WriteLine("Cannot create contacts to users who are not active");
                return;
            }
            Console.WriteLine("Enter the First Name of Contact");
            string fname = Console.ReadLine();
            Console.WriteLine("Enter the Last Name of Contact");
            string lname = Console.ReadLine();
            Console.WriteLine("Enter Is Active of Contact");
            bool.TryParse(Console.ReadLine(), out bool isActive);

            var contact = new Contact { F_Name = fname, L_Name = lname, isActive = isActive, User_Id = userId };
            uc.Contacts.Add(contact);
            uc.SaveChanges();
        }
        public void ViewContact()
        {
            Console.WriteLine("\n---Viewing Contacts---\n");
            var contacts = uc.Contacts.ToList();
            foreach (var contact in contacts)
            {
                Console.WriteLine($"ID : {contact.Contact_Id} , FirstName: {contact.F_Name}, LastName:{contact.L_Name}, isActive: {contact.isActive}, UserId : {contact.User_Id} ");
                Console.WriteLine("----------------");
            }
            Console.WriteLine();


            //var ActiveContacts = uc.Contacts.Where(contact => contact.isActive).ToList(); //active contacts

        }

        public void ViewContactUserDetails()
        {
            Console.WriteLine("\nViewing Contact - User - Contact_Details\n");

            var contacts = uc.Contacts.Include(contact => contact.User).Include(contact => contact.Contact_Detail).ToList();
            foreach(var contact in contacts)
            {
                Console.WriteLine($"ContactId: {contact.Contact_Id},ContactFirstName:  {contact.F_Name},ContactLastName: {contact.L_Name},ContanctIsActive: {contact.isActive},UserId: {contact.User_Id},UserFirstName: {contact.User.F_Name}");
                Console.WriteLine("Details: ---");
                foreach(var detail in contact.Contact_Detail)
                {
                    Console.WriteLine($"Type: {detail.Type}, Value: {detail.TypeValue}");
                    
                }
                Console.WriteLine("----------");
            }
        }

        public void ViewContactUserDetailsById()
        {
            Console.WriteLine("\nViewing Contact - User - Contact_Details\n");
            Console.WriteLine("Enter the Contact Id to get the details: ");
            int.TryParse(Console.ReadLine(), out int contactId);

            var contact = uc.Contacts.Include(contact => contact.User).Include(contact => contact.Contact_Detail).FirstOrDefault(contact=>contact.Contact_Id == contactId);
            //foreach (var contact in contacts)
            //{
                Console.WriteLine($"ContactId: {contact.Contact_Id},ContactFirstName:  {contact.F_Name},ContactLastName: {contact.L_Name},ContanctIsActive: {contact.isActive},UserId: {contact.User_Id},UserFirstName: {contact.User.F_Name}");
                Console.WriteLine("Details: ---");
                foreach (var detail in contact.Contact_Detail)
                {
                    Console.WriteLine($"Type: {detail.Type}, Value: {detail.TypeValue}");

                }
                Console.WriteLine("----------");
            //}
        }

        public Contact GetById() {
            Console.WriteLine("Enter the Id to find the Contact");
            int.TryParse(Console.ReadLine(), out int contactId);
            var contact = uc.Contacts.Find(contactId);
            return contact;
        }

        public void UpdateContact() {

            Console.WriteLine("\n---Updating Contact---\n");
            var contact = GetById();
            if (contact != null)
            {
                if (contact.isActive == false)
                {
                    Console.WriteLine("Contact is not Active to perform operations\n");
                    return;
                }

                Console.WriteLine("enter user id ");
                int.TryParse(Console.ReadLine(), out int userId);
                var user = uc.Users.Find(userId);
                if(user == null)
                {
                    Console.WriteLine("User does not exists");
                    return;
                }
                if (!user.isActive) //checking if user is active to update
                {
                    Console.WriteLine("Cannot create contacts to users who are not active");
                    return;
                }
                Console.WriteLine("Enter first name to update");
                contact.F_Name = Console.ReadLine();
                Console.WriteLine("Enter last name to update");
                contact.L_Name = Console.ReadLine();
                contact.User_Id = userId;
                uc.Contacts.Update(contact);
                uc.SaveChanges();
                return;
            }
        }
        public void DeleteContact() { //does not update the details after setting this false.

            Console.WriteLine("\n---Deleting Contact---\n");
            //sets the isActive to false;
            var contact = GetById();
            if (contact != null)
            {
                if (contact.isActive == false)
                {
                    Console.WriteLine("contact is not active to perform operations\n");
                    return;
                }
                contact.isActive = false;
                uc.Contacts.Update(contact);
                uc.SaveChanges();
                return;
            }
            Console.WriteLine("Did not found Any contact with the Id: ");
        }
    }
}
