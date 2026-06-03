using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using User_Contact_Code_First.Data;
using User_Contact_Code_First.Models;

namespace User_Contact_Code_First.Repository
{
    internal class UserRepository:IUserRepository
    {

        public UserContext uc { get; set; }

        public UserRepository()
        {
            uc = new UserContext();
        }
        public void AddUser()
        {
            Console.WriteLine("\n---Adding User---\n");
            Console.Write("Enter the first name: ");
            string fname = Console.ReadLine();
            Console.Write("Enter the last name: ");
            string lname = Console.ReadLine();
            Console.Write("Enter the user is admin true/false: ");
            bool.TryParse(Console.ReadLine(), out bool isadmin);

            var user = new User { F_Name = fname, L_Name = lname, isAdmin = isadmin };
            uc.Users.Add(user);
            uc.SaveChanges();
        }
        public void ViewUser()
        {
            Console.WriteLine("\n---Viewing Users----\n");

            var users = uc.Users.ToList();
            foreach(var user in users)
            {
                Console.WriteLine($"ID : {user.User_Id} , FirstName: {user.F_Name}, LastName:{user.L_Name}, isAdmin: {user.isAdmin}, isActive: {user.isActive} ");
                Console.WriteLine("----------------");
            }
            Console.WriteLine();
            var ActiveUsers = uc.Users.Where(user=> user.isActive).ToList(); //active contacts


        }

        public void ViewUserContacts()
        {
            Console.WriteLine("\n--Viewing User and  Contact Details---\n");
            var users = uc.Users.Include(user => user.Contacts).ToList();
            foreach(var user in users)
            {
                Console.WriteLine($"ID : {user.User_Id} , FirstName: {user.F_Name}, LastName:{user.L_Name}, isAdmin: {user.isAdmin}, isActive: {user.isActive}, CountOfContacts : {user.Contacts.Count} ");
                Console.WriteLine("---Contacts---");
                foreach(var contact in user.Contacts)
                {
                    Console.WriteLine($"ContactId: {contact.Contact_Id}, ContactFirtName: {contact.F_Name},ContactLastName: {contact.L_Name},ContactIsActive:  {contact.isActive}");
                }
                Console.WriteLine("-------------");
            }

        }

        public User GetById()
        {
            Console.WriteLine("Enter the Id to find the User");
            int.TryParse(Console.ReadLine(), out int userId);
            var user = uc.Users.Find(userId);
            return user;
        }

        public void UpdateUser()
        {
            Console.WriteLine("\n---Updating User---\n");
            var user = GetById();
            if (user != null)
            {
                if (user.isActive == false)
                {
                    Console.WriteLine("User is not Active to perform operations\n");
                    return;
                }
                Console.WriteLine("Enter first name to update");
                user.F_Name = Console.ReadLine();
                Console.WriteLine("Enter last name to update");
                user.L_Name = Console.ReadLine();
                Console.WriteLine("enter user is Admin? ");
                bool.TryParse(Console.ReadLine(), out bool isAdmin);
                user.isAdmin = isAdmin;
                uc.Users.Update(user);
                uc.SaveChanges();
                return;
            }
        }

        public void DeleteUser() //does not update the contact isActive
        {
            Console.WriteLine("\n---Deleting User---\n");
            //sets the isActive to false;
            var user = GetById();
            if(user != null)
            {
                if(user.isActive == false)
                {
                    Console.WriteLine("User is not active to perform operations\n");
                    return;
                }
                user.isActive = false;
                uc.Users.Update(user);
                uc.SaveChanges();
            }

        }
    }
}
