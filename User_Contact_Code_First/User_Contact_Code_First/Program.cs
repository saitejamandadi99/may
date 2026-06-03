using User_Contact_Code_First.Repository;

namespace User_Contact_Code_First
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserRepository ur = new UserRepository();
            ContactRepository cr = new ContactRepository();
            ContactDetailsRepository cdr = new ContactDetailsRepository();

            while (true)
            {
                Console.WriteLine("\n========== MENU ==========");

                Console.WriteLine("\n--- USER OPERATIONS ---");
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. View Users");
                Console.WriteLine("3. Update User");
                Console.WriteLine("4. Delete User");
                Console.WriteLine("5. View User Contacts");

                Console.WriteLine("\n--- CONTACT OPERATIONS ---");
                Console.WriteLine("6. Add Contact");
                Console.WriteLine("7. View Contacts");
                Console.WriteLine("8. Update Contact");
                Console.WriteLine("9. Delete Contact");
                Console.WriteLine("10. View Contact User Details");
                Console.WriteLine("11. View Contact User Details By Id");

                Console.WriteLine("\n--- CONTACT DETAILS OPERATIONS ---");
                Console.WriteLine("12. Add Contact Details");
                Console.WriteLine("13. View Contact Details");
                Console.WriteLine("14. Update Contact Details");
                Console.WriteLine("15. Delete Contact Details");
                Console.WriteLine("16. View Contact & Contact Details");

                Console.WriteLine("\n0. Exit");

                Console.WriteLine("\nEnter Your Choice:");

                int.TryParse(Console.ReadLine(), out int choice);

                switch (choice)
                {
                    // USER OPERATIONS

                    case 1:
                        ur.AddUser();
                        break;

                    case 2:
                        ur.ViewUser();
                        break;

                    case 3:
                        ur.UpdateUser();
                        break;

                    case 4:
                        ur.DeleteUser();
                        break;

                    case 5:
                        ur.ViewUserContacts();
                        break;


                    // CONTACT OPERATIONS

                    case 6:
                        cr.AddContact();
                        break;

                    case 7:
                        cr.ViewContact();
                        break;

                    case 8:
                        cr.UpdateContact();
                        break;

                    case 9:
                        cr.DeleteContact();
                        break;

                    case 10:
                        cr.ViewContactUserDetails();
                        break;

                    case 11:
                        cr.ViewContactUserDetailsById();
                        break;


                    // CONTACT DETAILS OPERATIONS

                    case 12:
                        cdr.AddContactDetails();
                        break;

                    case 13:
                        cdr.ViewContactDetails();
                        break;

                    case 14:
                        cdr.UpdateContactDetails();
                        break;

                    case 15:
                        cdr.DeleteContactDetails();
                        break;

                    case 16:
                        cdr.ViewContact_ContactDetails();
                        break;


                    // EXIT

                    case 0:
                        Console.WriteLine("Application Exited");
                        return;


                    // INVALID INPUT

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}
